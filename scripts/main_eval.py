#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Avaliador de LLMs (Ollama + LiteLLM) no benchmark Exercism - TCC / UFV.

Replica a metodologia do script.py:
  * linguagens: Python, Java, C# (Object Oriented); Elixir, F#, Clojure (Functional)
  * 30 exercícios (AMOSTRA_SLUGS) x N amostras por exercício (Pass@N)
  * prompt com instruções (.docs/instructions.md) + código inicial (stub)
  * a solução é injetada no arquivo que os testes realmente importam
  * métricas: Acertos_em_N, Pass@N e BLEU médio contra o exemplar (.meta)

Pré-requisito: repositórios clonados em $BASE_REPOS_DIR (padrão ~/repos_exercism):
    git clone --depth 1 https://github.com/exercism/python  ~/repos_exercism/python
    git clone --depth 1 https://github.com/exercism/elixir  ~/repos_exercism/elixir
    (idem para csharp, fsharp, java e clojure)
Os nomes das pastas devem ser: python, elixir, csharp, fsharp, java, clojure.
"""
import argparse
import csv
import glob
import json
import os
import re
import shutil
import signal
import subprocess
import sys
import tempfile
import time

import litellm
from litellm import completion

# Limites de CPU (o PBS mata o job se o uso médio passar do ppn solicitado)
N_CPUS = int(os.environ.get("N_CPUS", "5"))
TEST_CPUS = int(os.environ.get("TEST_CPUS", str(min(4, N_CPUS))))

# ==============================================================================
# CONFIGURAÇÃO DO EXPERIMENTO (mesma do script.py)
# ==============================================================================
LANGUAGES = {
    # naming: convenção do nome do arquivo (fallback) | src_dir: pasta do arquivo-alvo (fallback)
    "python": {"paradigm": "Object Oriented", "ext": "py", "naming": "snake", "src_dir": "",
               "cmd_test": [sys.executable, "-m", "pytest", "--tb=short", "-x"]},
    "elixir": {"paradigm": "Functional", "ext": "ex", "naming": "snake", "src_dir": "lib",
               "cmd_test": ["mix", "test"]},
    "csharp": {"paradigm": "Object Oriented", "ext": "cs", "naming": "pascal", "src_dir": "",
               "cmd_test": ["dotnet", "test", "--nologo", "-m:1", "-nodeReuse:false", "-p:UseSharedCompilation=false"]},
    "fsharp": {"paradigm": "Functional", "ext": "fs", "naming": "pascal", "src_dir": "",
               "cmd_test": ["dotnet", "test", "--nologo", "-m:1", "-nodeReuse:false", "-p:UseSharedCompilation=false"]},
    "java": {"paradigm": "Object Oriented", "ext": "java", "naming": "pascal", "src_dir": "src/main/java",
             "cmd_test": ["./gradlew", "test", "--no-daemon", "--max-workers=2"]},
    "clojure": {"paradigm": "Functional", "ext": "clj", "naming": "snake", "src_dir": "src",
                "cmd_test": ["lein", "test"]},
}

AMOSTRA_SLUGS = [
    "raindrops", "collatz-conjecture", "resistor-color-trio", "protein-translation",
    "dnd-character", "series", "proverb", "queen-attack", "robot-simulator",
    "matching-brackets", "state-of-tic-tac-toe", "meetup", "list-ops", "simple-cipher",
    "binary-search-tree", "game-of-life", "food-chain", "transpose", "killer-sudoku-helper",
    "crypto-square", "say", "complex-numbers", "knapsack", "diamond", "poker",
    "connect", "zebra-puzzle", "go-counting", "zipper", "pov",
]


def parse_args():
    p = argparse.ArgumentParser(description="Exercism Benchmark LLM Evaluator - UFV Cluster")
    p.add_argument("model", type=str, help="Nome do modelo Ollama (ex: deepseek-r1:32b)")
    p.add_argument("temperature", nargs="?", type=float, default=0.2,
                   help="Temperatura (padrão 0.2, como no script.py)")
    p.add_argument("--output", type=str, default="resultados_tcc.csv",
                   help="CSV de resumo por exercício; detalhes por amostra vão em <output>_amostras.csv")
    p.add_argument("--api_base", type=str, default="http://localhost:11434")
    p.add_argument("--n_samples", type=int, default=5, help="Amostras por exercício (Pass@N)")
    p.add_argument("--max_tokens", type=int, default=8192,
                   help="Máx. de tokens gerados. Modelos R1 gastam muitos tokens pensando: não use valores baixos")
    p.add_argument("--num_thread", type=int, default=N_CPUS,
                   help="Threads do llama.cpp/Ollama (deve ser <= ppn do PBS)")
    p.add_argument("--num_ctx", type=int, default=8192, help="Janela de contexto do Ollama (num_ctx)")
    p.add_argument("--test_timeout", type=int, default=300,
                   help="Timeout (s) dos testes (dotnet/gradle/lein compilam do zero e dividem CPU com o Ollama)")
    p.add_argument("--request_timeout", type=float, default=86400.0, help="Timeout (s) de cada geração")
    p.add_argument("--languages", nargs="+", default=list(LANGUAGES), choices=list(LANGUAGES))
    p.add_argument("--slugs", nargs="+", default=AMOSTRA_SLUGS,
                   help="Subconjunto de exercícios (útil para um teste rápido)")
    return p.parse_args()


# ==============================================================================
# EXERCÍCIO: LOCALIZAÇÃO DE ARQUIVOS
# ==============================================================================
def find_exercise(base_dir, lang, slug):
    for path in (os.path.join(base_dir, lang, "exercises", "practice", slug),
                 os.path.join(base_dir, lang, slug)):
        if os.path.isdir(path):
            return path
    return None


def read_config(ex_path):
    try:
        with open(os.path.join(ex_path, ".meta", "config.json"), encoding="utf-8") as f:
            return json.load(f)
    except Exception:
        return {}


def fallback_target(ex_path, lang, slug):
    cfg = LANGUAGES[lang]
    parts = slug.split("-")
    base = "_".join(parts) if cfg["naming"] == "snake" else "".join(w.capitalize() for w in parts)
    filename = f"{base}.{cfg['ext']}"
    for root, _, files in os.walk(ex_path):
        if ".meta" in root.split(os.sep):
            continue
        if filename in files:
            return os.path.join(root, filename)
    return os.path.join(ex_path, cfg["src_dir"], filename)


def resolve_target(ex_path, lang, slug, cfg):
    """Arquivo que os testes importam (stub): config.json do Exercism, senão heurística."""
    solution_files = cfg.get("files", {}).get("solution", [])
    if solution_files:
        return os.path.join(ex_path, solution_files[0])
    return fallback_target(ex_path, lang, slug)


def read_exemplar(ex_path, cfg, target):
    # "exemplar" (exercícios de conceito) ou "example" (práticos; no Java fica em
    # .meta/src/reference/java/, sem "example" no nome). Com vários arquivos, vale o
    # que tem o mesmo nome do arquivo-alvo.
    files = cfg.get("files", {})
    files = files.get("exemplar", []) + files.get("example", [])
    files.sort(key=lambda f: os.path.basename(f) != os.path.basename(target))
    candidates = [os.path.join(ex_path, f) for f in files]
    meta = os.path.join(ex_path, ".meta")
    if not candidates and os.path.isdir(meta):
        for root, _, fs in os.walk(meta):
            for f in fs:
                if "exemplar" in f.lower() or "example" in f.lower():
                    candidates.append(os.path.join(root, f))
    for c in candidates:
        try:
            with open(c, encoding="utf-8") as fh:
                return fh.read()
        except Exception:
            continue
    return None


def enable_tests(ex_path, lang, target):
    """O Exercism desativa quase todos os testes por padrão (Skip no C#/F#, @Ignore no Java,
    @tag :pending no Elixir). Sem reativá-los, 'passar' seria um falso positivo."""
    rules = {
        "csharp": ((".cs",), r'\(\s*Skip\s*=\s*"[^"]*"\s*\)', ""),
        "fsharp": ((".fs",), r'\(\s*Skip\s*=\s*"[^"]*"\s*\)', ""),
        "java": ((".java",), r"^[ \t]*@(?:Ignore|Disabled)\b.*\n", ""),
        "elixir": ((".exs",), r"^[ \t]*@tag\s+:pending\s*\n", ""),
    }
    if lang not in rules:
        return
    exts, pattern, repl = rules[lang]
    for root, _, files in os.walk(ex_path):
        for f in files:
            path = os.path.join(root, f)
            if path == target or not f.endswith(exts) or "test" not in f.lower():
                continue
            with open(path, encoding="utf-8", errors="ignore") as fh:
                text = fh.read()
            new = re.sub(pattern, repl, text, flags=re.MULTILINE)
            if new != text:
                with open(path, "w", encoding="utf-8") as fh:
                    fh.write(new)


def load_context(ex_path, target):
    instrucoes, stub = "", ""
    doc = os.path.join(ex_path, ".docs", "instructions.md")
    if os.path.exists(doc):
        with open(doc, encoding="utf-8") as f:
            instrucoes = f.read()
        # Requisitos específicos da trilha (ex.: exceções que os testes exigem, como
        # ValueError em collatz-conjecture). O aluno no Exercism vê este arquivo junto
        # com instructions.md; sem ele a solução pode entrar em loop infinito nos testes.
        append = os.path.join(ex_path, ".docs", "instructions.append.md")
        if os.path.exists(append):
            with open(append, encoding="utf-8") as f:
                instrucoes = instrucoes.rstrip() + "\n\n" + f.read()
    if os.path.exists(target):
        with open(target, encoding="utf-8") as f:
            stub = f.read()
    return instrucoes, stub


# ==============================================================================
# PROMPT E EXTRAÇÃO DE CÓDIGO
# ==============================================================================
def build_prompt(lang, paradigma, contexto, stub=""):
    prompt = f"""You are a Software Engineer specialized in {lang.upper()}. You rigorously adopt the {paradigma} paradigm.

Solve the following programming challenge:

--- INSTRUCTIONS ---
{contexto}
--- END OF INSTRUCTIONS ---
"""
    if stub.strip():
        prompt += f"""
--- STARTER CODE / REQUIRED SIGNATURE ---
{stub}
--- END OF STARTER CODE ---

CRITICAL: You MUST keep the exact function/class/method names and parameters from the starter code above.
"""
    prompt += f"""
Strict rules for your answer:
1. Return ONLY the implementation code inside ```{lang} ... ```.
2. Do NOT change function/class signatures specified in the starter code.
3. Don't write any explanation, introduction, or text outside the block of code.
"""
    return prompt


def strip_reasoning(text):
    """Remove o raciocínio (<think>...</think>) de modelos R1 antes de procurar código."""
    if "</think>" in text:
        text = text.split("</think>")[-1]
    text = re.sub(r"<think>.*", "", text, flags=re.DOTALL)  # raciocínio truncado
    return text.strip()


def extract_code(response_text):
    text = strip_reasoning(response_text or "")
    match = re.search(r"```(?:[a-zA-Z0-9_+#-]+)?\n(.*?)```", text, re.DOTALL)
    return match.group(1).strip() if match else text


# ==============================================================================
# BLEU
# ==============================================================================
def load_bleu():
    """Importa o NLTK a partir de /tmp (evita conflito com arquivos locais, como no script.py)."""
    cwd = os.getcwd()
    try:
        os.chdir("/tmp")
        from nltk.translate.bleu_score import sentence_bleu, SmoothingFunction
        return sentence_bleu, SmoothingFunction().method1
    except ImportError:
        return None
    finally:
        os.chdir(cwd)


def tokenize(code):
    return re.findall(r"\w+|[^\w\s]", code)


def bleu_score(bleu, hyp_code, ref_code):
    sentence_bleu, smooth = bleu
    return sentence_bleu([tokenize(ref_code)], tokenize(hyp_code), smoothing_function=smooth)


# ==============================================================================
# EXECUÇÃO DOS TESTES
# ==============================================================================
def summarize_error(output):
    keys = ["ImportError", "SyntaxError", "AttributeError", "NameError", "FAILED",
            "E   ", "** (", "error:", "CompileError", "error CS", "error FS", "Failed ",
            "FAIL in", "ERROR in", "Syntax error", "Exception"]
    lines = []
    for line in output.split("\n"):
        s = line.strip()
        if s and not s.startswith("=") and not s.startswith("_") and any(k in s for k in keys):
            lines.append(s)
    detalhe = " | ".join(lines[:2]) if lines else "Falha nos testes (sem detalhe reconhecido)"
    return detalhe[:200]


def run_tests(lang, ex_path, timeout):
    """Retorna (passou, returncode, tempo_s, erro). Mata todo o grupo de processos no timeout."""
    cmd = list(LANGUAGES[lang]["cmd_test"])
    if lang == "java" and not os.path.exists(os.path.join(ex_path, "gradlew")):
        cmd = ["gradle", "test", "--no-daemon", "--max-workers=2"]
    env = os.environ.copy()
    env.update({"PYTHONDONTWRITEBYTECODE": "1", "HEX_OFFLINE": "1", "MIX_ENV": "test",
                "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1",
                "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1", "DOTNET_CLI_USE_MSBUILD_SERVER": "0",
                "MSBUILDDISABLENODEREUSE": "1",
                "DOTNET_PROCESSOR_COUNT": str(TEST_CPUS),
                "JAVA_TOOL_OPTIONS": f"-XX:ActiveProcessorCount={TEST_CPUS} -XX:ParallelGCThreads={TEST_CPUS} -XX:CICompilerCount=2",
                "LEIN_JVM_OPTS": f"-XX:ActiveProcessorCount={TEST_CPUS} -XX:ParallelGCThreads={TEST_CPUS}",
                "ERL_FLAGS": f"+S {TEST_CPUS}:{TEST_CPUS} +A 2",
                "OMP_NUM_THREADS": str(TEST_CPUS), "OPENBLAS_NUM_THREADS": str(TEST_CPUS)})
    start = time.time()
    try:
        proc = subprocess.Popen(cmd, cwd=ex_path, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                                text=True, env=env, start_new_session=True)
    except Exception as e:
        return False, -3, 0.0, f"Falha ao iniciar '{cmd[0]}': {e}"
    try:
        out, err = proc.communicate(timeout=timeout)
    except subprocess.TimeoutExpired:
        try:
            os.killpg(proc.pid, signal.SIGKILL)
        except ProcessLookupError:
            pass
        # Processos que saem do grupo (servidor de build do dotnet, epmd do Erlang) podem manter
        # os pipes abertos: sem limite, este communicate() esperaria para sempre
        try:
            proc.communicate(timeout=30)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            for pipe in (proc.stdout, proc.stderr):
                try:
                    pipe.close()
                except OSError:
                    pass
        return False, -1, round(time.time() - start, 2), f"Timeout dos testes ({timeout}s)"
    elapsed = round(time.time() - start, 2)
    if proc.returncode == 0:
        return True, 0, elapsed, ""
    return False, proc.returncode, elapsed, summarize_error((out or "") + "\n" + (err or ""))


# ==============================================================================
# CSV
# ==============================================================================
def init_csv(path, header):
    """Cria o CSV. Se ele já existe com um cabeçalho antigo (colunas novas só no final),
    acrescenta as colunas novas, vazias nas linhas antigas (backup em <path>.bak)."""
    if not os.path.exists(path):
        with open(path, "w", newline="", encoding="utf-8") as f:
            csv.writer(f).writerow(header)
        return
    with open(path, newline="", encoding="utf-8") as f:
        rows = list(csv.reader(f))
    if not rows or rows[0] == header:
        return
    old = rows[0]
    if header[:len(old)] != old:
        print(f"AVISO: cabeçalho de {path} difere do esperado; arquivo mantido como está.", flush=True)
        return
    shutil.copy2(path, path + ".bak")
    tmp = path + ".tmp"
    with open(tmp, "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(header)
        for r in rows[1:]:
            w.writerow(r + [""] * (len(header) - len(r)))
    os.replace(tmp, path)
    print(f"{path}: colunas {header[len(old):]} adicionadas (backup em {path}.bak)", flush=True)


def append_row(path, row):
    with open(path, "a", newline="", encoding="utf-8") as f:
        csv.writer(f).writerow(row)
        f.flush()


def load_done(path):
    done = set()
    if os.path.exists(path):
        with open(path, newline="", encoding="utf-8") as f:
            for r in csv.DictReader(f):
                done.add((r["Linguagem"], r["Exercicio"], r["Modelo"], r["Temperatura"]))
    return done


# Returncodes de falha de infraestrutura (não do modelo): -2 = erro na geração/conexão,
# -3 = toolchain de testes não iniciou. Essas amostras são refeitas na retomada.
RETRY_CODES = {"-2", "-3"}
# -5 = o Ollama abortou a geração por repetição (loop do modelo). Linhas antigas desse caso
# foram gravadas como -2 e são reconhecidas pela mensagem.
REPEAT_LIMIT = "token repeat limit reached"


def load_samples(path):
    """Amostras já registradas, por (lang, slug, modelo, temp, nº). A última linha de cada
    chave vence, e falhas de infraestrutura ficam de fora para serem geradas de novo."""
    rows = {}
    if os.path.exists(path):
        with open(path, newline="", encoding="utf-8") as f:
            for r in csv.DictReader(f):
                rows[(r["Linguagem"], r["Exercicio"], r["Modelo"], r["Temperatura"], r["Amostra"])] = r
    return {k: r for k, r in rows.items()
            if r["Returncode"] not in RETRY_CODES or REPEAT_LIMIT in r["Erro"]}


def completo_em_outra_frente(out_samples, model, temp, lang, slug, n):
    """Nome do CSV de outra frente do mesmo modelo que já tem as n amostras deste exercício
    (ou None). Permite abrir uma frente extra para adiantar uma linguagem (ex.: LANGS=clojure)
    sem que a frente original a refaça quando chegar nela. É relido a cada exercício porque
    a outra frente pode terminar depois que este job começou."""
    pasta = os.path.dirname(os.path.abspath(out_samples))
    nome = model[len("ollama/"):] if model.startswith("ollama/") else model
    prefixo = "resultados_" + re.sub(r"[/:]", "_", nome) + "_"
    for path in sorted(glob.glob(os.path.join(pasta, glob.escape(prefixo) + "*_amostras.csv"))):
        if os.path.abspath(path) == os.path.abspath(out_samples):
            continue
        feitas = load_samples(path)
        if all((lang, slug, model, str(temp), str(i)) in feitas for i in range(1, n + 1)):
            return os.path.basename(path)
    return None


# ==============================================================================
# MAIN
# ==============================================================================
def main():
    args = parse_args()
    litellm.request_timeout = args.request_timeout

    model = args.model if args.model.startswith("ollama/") else f"ollama/{args.model}"
    n = args.n_samples

    base_dir = os.environ.get("BASE_REPOS_DIR", os.path.join(os.path.expanduser("~"), "repos_exercism"))
    if not os.path.isdir(base_dir):
        print(f"ERRO: diretório de repositórios '{base_dir}' não encontrado.")
        sys.exit(1)

    out_summary = args.output
    stem = os.path.splitext(out_summary)[0]
    out_samples = f"{stem}_amostras.csv"
    solutions_dir = f"{stem}_solucoes"

    init_csv(out_summary, ["Linguagem", "Paradigma", "Exercicio", "Modelo", "Temperatura",
                           f"Acertos_em_{n}", f"Pass@{n}", "BLEU_Medio"])
    init_csv(out_samples, ["Linguagem", "Exercicio", "Modelo", "Temperatura", "Amostra", "Passou",
                           "Returncode", "Tempo_Geracao_s", "Tempo_Teste_s", "Finish_Reason",
                           "BLEU", "Erro", "Tokens_Prompt", "Tokens_Gerados"])
    done = load_done(out_summary)
    done_samples = load_samples(out_samples)
    bleu = load_bleu()
    if bleu is None:
        print("AVISO: nltk não encontrado; BLEU será 0.0")

    print(f"=== [BENCHMARK] Modelo: {model} | T={args.temperature} | N={n} | Saída: {out_summary} ===", flush=True)

    total_pass = total_ex = infra_err = 0
    nao_encontrados = []
    for lang in args.languages:
        cfg_lang = LANGUAGES[lang]
        paradigma, ext = cfg_lang["paradigm"], cfg_lang["ext"]
        print(f"\n=== LINGUAGEM: {lang.upper()} ({paradigma}) ===", flush=True)

        # Sem o toolchain, cada amostra gastaria uma geração inteira para terminar em -3:
        # sai logo (o submeter_tcc.sh trata como "falha rápida" e encerra a cadeia)
        tool = cfg_lang["cmd_test"][0]
        if not os.path.isabs(tool) and not tool.startswith("./") and shutil.which(tool) is None:
            print(f"ERRO: '{tool}' não está no PATH; impossível testar {lang}.", flush=True)
            sys.exit(2)

        for slug in args.slugs:
            key = (lang, slug, model, str(args.temperature))
            completo = all((lang, slug, model, str(args.temperature), str(i)) in done_samples
                           for i in range(1, n + 1))
            if key in done and completo:
                print(f"[{lang}/{slug}] já registrado, pulando.", flush=True)
                continue
            outra = completo_em_outra_frente(out_samples, model, args.temperature, lang, slug, n)
            if outra:
                print(f"[{lang}/{slug}] já completo em {outra} (outra frente), pulando.", flush=True)
                continue

            ex_src = find_exercise(base_dir, lang, slug)
            if not ex_src:
                print(f"[{lang}/{slug}] AVISO: exercício não encontrado em {base_dir}. Pulando.", flush=True)
                nao_encontrados.append(f"{lang}/{slug}")
                continue

            # Cópia isolada: o repositório original nunca é modificado
            tmp_root = tempfile.mkdtemp(prefix=f"{lang}_{slug}_")
            try:
                ex_path = os.path.join(tmp_root, slug)
                shutil.copytree(ex_src, ex_path)

                cfg = read_config(ex_path)
                target = resolve_target(ex_path, lang, slug, cfg)
                instrucoes, stub = load_context(ex_path, target)
                if not instrucoes:
                    print(f"[{lang}/{slug}] AVISO: .docs/instructions.md ausente. Pulando.", flush=True)
                    continue
                exemplar = read_exemplar(ex_path, cfg, target)
                # Remove .meta da cópia: o exemplar não pode ser compilado junto nem ficar acessível
                shutil.rmtree(os.path.join(ex_path, ".meta"), ignore_errors=True)
                enable_tests(ex_path, lang, target)
                prompt = build_prompt(lang, paradigma, instrucoes, stub)

                hist_dir = os.path.join(solutions_dir, lang, slug)
                os.makedirs(hist_dir, exist_ok=True)

                acertos, scores, infra_ex = 0, [], 0
                print(f"\n[{lang}/{slug}] arquivo-alvo: {os.path.relpath(target, ex_path)}", flush=True)

                for i in range(1, n + 1):
                    prev = done_samples.get((lang, slug, model, str(args.temperature), str(i)))
                    if prev:  # retomada: reaproveita o resultado já gravado
                        ok = prev["Passou"] == "True"
                        acertos += int(ok)
                        if prev["BLEU"] != "":
                            scores.append(float(prev["BLEU"]))
                        print(f"   -> Amostra {i}/{n}: já registrada ({'PASSOU' if ok else 'FALHOU'}), pulando.",
                              flush=True)
                        continue
                    print(f"   -> Amostra {i}/{n}: gerando...", end="", flush=True)
                    t0 = time.time()
                    passed, ret, t_test, err, finish, b = False, -2, 0.0, "", "", ""
                    tok_p, tok_g = "", ""
                    try:
                        resp = completion(
                            model=model,
                            messages=[{"role": "user", "content": prompt}],
                            api_base=args.api_base,
                            temperature=args.temperature,
                            max_tokens=args.max_tokens,
                            num_ctx=args.num_ctx,
                            num_thread=args.num_thread,
                            timeout=args.request_timeout,
                        )
                        t_gen = round(time.time() - t0, 2)
                        choice = resp.choices[0]
                        finish = getattr(choice, "finish_reason", "") or ""
                        # O finish_reason do Ollama via LiteLLM vem "stop" mesmo quando a geração
                        # é cortada: a contagem de tokens é o que permite identificar truncamento.
                        usage = getattr(resp, "usage", None)
                        tok_p = getattr(usage, "prompt_tokens", "") or ""
                        tok_g = getattr(usage, "completion_tokens", "") or ""
                        content = choice.message.content or ""
                        code = extract_code(content)

                        # Resposta bruta (com o raciocínio): distingue raciocínio longo de loop
                        raw = content
                        reasoning = getattr(choice.message, "reasoning_content", None)
                        if reasoning and reasoning not in content:
                            raw = f"<think>\n{reasoning}\n</think>\n{content}"
                        with open(os.path.join(hist_dir, f"solucao_v{i}.raw.txt"), "w", encoding="utf-8") as f:
                            f.write(raw)
                        with open(os.path.join(hist_dir, f"solucao_v{i}.{ext}"), "w", encoding="utf-8") as f:
                            f.write(code)

                        if not code:
                            err, ret = f"Resposta vazia (finish_reason={finish}, tokens={tok_g})", -4
                        else:
                            os.makedirs(os.path.dirname(target), exist_ok=True)
                            with open(target, "w", encoding="utf-8") as f:
                                f.write(code)
                            if exemplar and bleu:
                                b = round(bleu_score(bleu, code, exemplar), 4)
                                scores.append(b)
                            passed, ret, t_test, err = run_tests(lang, ex_path, args.test_timeout)
                    except Exception as e:
                        t_gen = round(time.time() - t0, 2)
                        err = str(e).replace("\n", " ")[:200]
                        if REPEAT_LIMIT in err:  # o Ollama abortou um loop do modelo: não é infra
                            ret = -5

                    if passed:
                        acertos += 1
                    status = "PASSOU" if passed else f"FALHOU ({err[:90]})"
                    print(f" [{status}] gen={t_gen}s teste={t_test}s finish={finish} tokens={tok_g}", flush=True)
                    append_row(out_samples, [lang, slug, model, args.temperature, i, passed, ret,
                                             t_gen, t_test, finish, b, err, tok_p, tok_g])
                    if ret in (-2, -3):
                        infra_err += 1
                        infra_ex += 1

                if infra_ex:  # sem linha de resumo: o exercício é retomado na próxima execução
                    print(f"[{lang}/{slug}] {infra_ex} amostra(s) com falha de infraestrutura; "
                          "resumo adiado até serem refeitas.", flush=True)
                    continue
                pass_k = 1.0 if acertos >= 1 else 0.0
                bleu_medio = round(sum(scores) / len(scores), 4) if scores else 0.0
                total_pass += int(pass_k)
                total_ex += 1
                print(f"[{lang}/{slug}] Pass@{n}={pass_k:.1f} | acertos={acertos}/{n} | BLEU={bleu_medio:.4f}", flush=True)
                append_row(out_summary, [lang, paradigma, slug, model, args.temperature,
                                         acertos, pass_k, bleu_medio])
            finally:
                shutil.rmtree(tmp_root, ignore_errors=True)

    print(f"\n=== CONCLUÍDO: Pass@{n} = {total_pass}/{total_ex} exercícios nesta execução ===", flush=True)
    if infra_err:
        print(f"AVISO: {infra_err} amostra(s) com falha de infraestrutura (Returncode -2/-3); "
              "serão refeitas automaticamente se você rodar de novo.", flush=True)
        sys.exit(3)  # código != 0: o submeter_tcc.sh não marca a frente como concluída
    if nao_encontrados:
        # As seis trilhas têm os 30 exercícios: faltar algum é cópia incompleta dos repositórios
        print(f"ERRO: {len(nao_encontrados)} exercício(s) não encontrado(s): {', '.join(nao_encontrados)}",
              flush=True)
        sys.exit(4)


if __name__ == "__main__":
    main()
