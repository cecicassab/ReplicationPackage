#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Análise dos CSVs de amostras gerados pelo main_eval.py (só biblioteca padrão).

  * remove amostras duplicadas (jobs paralelos gravando o mesmo exercício): vale a
    primeira ocorrência de cada (linguagem, exercício, modelo, temperatura, amostra)
  * classifica cada amostra (passou, falha de teste, erro de compilação, timeout,
    truncada, ...), separando o truncamento (limite de tokens) das falhas do modelo
  * gera as tabelas do texto (títulos em inglês), uma por questão de pesquisa:
      1  Overall code generation results                (panorama: modelo x linguagem)
      2  ... by programming paradigm                    (RQ1: OO vs. FP)
      3  ... by exercise difficulty                     (RQ2: dificuldade x paradigma)
      4  ... across LLMs                                (RQ3: modelos dentro de cada paradigma)
      5  ... by model size                              (RQ4: tamanho x paradigma)
      6  ... across programming languages               (RQ5: linguagens dentro do paradigma)
      7  testes estatísticos OO vs. FP                  (RQ1/RQ2: Wilcoxon pareado)
      8  testes entre pares de modelos, no geral e
         dentro de cada paradigma                       (RQ3/RQ4: Wilcoxon + McNemar, Holm)
      9  testes entre linguagens do mesmo paradigma e
         pares OO/FP do mesmo ecossistema (C#/F#, Java/Clojure) (RQ5: Wilcoxon + McNemar, Holm)
     10  ... by model size within a model family         (RQ4: mesmo nome no Ollama, vários tamanhos,
                                                         ex.: qwen2.5-coder 7B/14B/32B)
     11  testes entre os tamanhos de cada família        (RQ4: Wilcoxon + McNemar, Holm)
    (10 e 11 só aparecem se algum modelo tiver dois ou mais tamanhos nos CSVs)
    e as suplementares: S1 cobertura (exercícios completos), S2 desfechos das amostras,
    S3 sensibilidade ao limite de tokens, S4 acertos por exercício (uma por linguagem),
    S5 custo de geração (tempo por amostra, tokens, tokens/s, horas por amostra aprovada)

Métricas: pass@N e BLEU médio (só amostras com código); --pass1 acrescenta pass@1.
Tamanho do modelo: lido do nome no Ollama ("qwen2.5-coder:32b" -> 32B); para nomes sem
tamanho, informe com --tamanho nome=7 (pode repetir).

Uso:
    python analisar_resultados.py resultados_*_amostras.csv [--tabelas pasta] [--virgula]
        [--pass1] [--tamanho nome=7] [--n 5] [--max_tokens 8192] [--num_ctx 8192]
        [--retestes retestes.csv]   (resultado do retestar_timeouts.py para as amostras com timeout)

Os modelos aparecem na ordem dos arquivos passados. Com --tabelas, cada tabela também é
gravada em .csv (separador ';') e em .tex (requer \\usepackage{booktabs}; inclua no
texto com \\input{pasta/tab1_overall.tex}). --virgula usa vírgula decimal.
"""
import argparse
import collections
import csv
import math
import os
import re
import statistics

# Falhas de infraestrutura (não do modelo); o main_eval.py as refaz na retomada
INFRA_CODES = {"-2", "-3"}
# Sem bloco ``` fechado, o extract_code devolve o texto inteiro e o "código" vira prosa
# (ex.: "To solve this problem..."), em geral porque a geração foi cortada no meio do bloco
PROSA = re.compile(r"line \d+ \|\s*E\s+(To solve|We need|First,|\d+\.\s|-\s|\*\*)")
# Geração abortada pelo Ollama por repetição (loop do modelo): -5, ou -2 nas linhas antigas
REPEAT_LIMIT = "token repeat limit reached"
# Erros de compilação/sintaxe das seis linguagens (o resto das falhas é falha de teste)
COMPILACAO = re.compile(r"SyntaxError|IndentationError|CompileError|TokenMissingError|MismatchedDelimiterError"
                        r"|compile\w*Java FAILED|error CS\d+|error FS\d+|Syntax error (?:compiling|reading)"
                        r"|CompilerException|cannot compile")

CATEGORIAS = ["passou", "falha_teste", "erro_compilacao", "timeout_teste", "truncado",
              "texto_sem_codigo", "resposta_vazia", "loop"]
ROTULO_CAT = {"passou": "Passed", "falha_teste": "Test failure", "erro_compilacao": "Compilation error",
              "timeout_teste": "Timeout", "truncado": "Truncated", "texto_sem_codigo": "No code block",
              "resposta_vazia": "Empty response", "loop": "Loop"}

LANG_ORDER = ["python", "java", "csharp", "elixir", "fsharp", "clojure"]
LANG_NOME = {"python": "Python", "java": "Java", "csharp": "C#",
             "elixir": "Elixir", "fsharp": "F#", "clojure": "Clojure"}
PARADIGMA = {"python": "OO", "java": "OO", "csharp": "OO",
             "elixir": "FP", "fsharp": "FP", "clojure": "FP"}
PARADIGMA_NOME = {"OO": "Object-oriented (OO)", "FP": "Functional (FP)"}
# Pares OO/FP do mesmo ecossistema: isolam o paradigma com runtime e bibliotecas em comum
ECOSSISTEMAS = [(".NET", "csharp", "fsharp"), ("JVM", "java", "clojure")]

# Blocos do sorteio (exercicios.txt), cada um em ordem de dificuldade média
BLOCOS = {
    "Easy": ["raindrops", "collatz-conjecture", "resistor-color-trio", "protein-translation",
             "dnd-character", "series", "proverb", "queen-attack", "robot-simulator",
             "matching-brackets"],
    "Medium": ["state-of-tic-tac-toe", "meetup", "list-ops", "simple-cipher", "binary-search-tree",
               "game-of-life", "food-chain", "transpose", "killer-sudoku-helper", "crypto-square",
               "say", "complex-numbers", "knapsack", "diamond", "poker", "connect", "zebra-puzzle",
               "go-counting"],
    "Hard": ["zipper", "pov"],
}
BLOCO_DE = {s: b for b, ss in BLOCOS.items() for s in ss}
ORDEM_EX = [s for ss in BLOCOS.values() for s in ss]

LATEX_ESC = {"\\": r"\textbackslash{}", "&": r"\&", "%": r"\%", "$": r"\$", "#": r"\#", "_": r"\_",
             "{": r"\{", "}": r"\}", "~": r"\textasciitilde{}", "^": r"\textasciicircum{}", "†": r"\dag{}",
             # sem equivalente no pdfLaTeX com utf8: viram comandos de matemática
             "Δ": r"$\Delta$", "≥": r"$\geq$", "≈": r"$\approx$", "−": r"$-$", "×": r"$\times$",
             "–": "--", "—": "---"}

SEP_DEC = "."  # --virgula troca por ","


def is_infra(r):
    return r["Returncode"] in INFRA_CODES and REPEAT_LIMIT not in (r.get("Erro") or "")


def parse_args():
    p = argparse.ArgumentParser(description="Análise dos resultados do main_eval.py")
    p.add_argument("arquivos", nargs="+", help="CSVs *_amostras.csv")
    p.add_argument("--n", type=int, default=5, help="Amostras por exercício (pass@N)")
    p.add_argument("--max_tokens", type=int, default=8192, help="Valor usado no experimento")
    p.add_argument("--num_ctx", type=int, default=8192, help="Valor usado no experimento")
    p.add_argument("--margem", type=int, default=32,
                   help="Folga (tokens) para considerar que o limite foi atingido")
    p.add_argument("--saida", default="amostras_dedup.csv",
                   help="CSV com as amostras sem duplicatas e a coluna Categoria")
    p.add_argument("--tabelas", help="Pasta onde gravar cada tabela em .csv e .tex")
    p.add_argument("--virgula", action="store_true", help="Vírgula como separador decimal")
    p.add_argument("--pass1", action="store_true", help="Acrescenta pass@1 às métricas")
    p.add_argument("--tamanho", action="append", default=[], metavar="NOME=BILHOES",
                   help="Tamanho de um modelo sem tamanho no nome (ex.: phi3:mini=3.8)")
    p.add_argument("--retestes", metavar="CSV",
                   help="retestes.csv do retestar_timeouts.py: substitui o resultado dos testes "
                        "das amostras que deram timeout")
    return p.parse_args()


def aplicar_retestes(rows, path):
    """Troca Passou/Returncode/Erro/Tempo_Teste_s pelo reteste (mesmo código, limite maior).
    Só vale para amostras cuja linha usada ainda é um timeout (-1)."""
    aplicados = mudaram = 0
    with open(path, newline="", encoding="utf-8") as f:
        for t in csv.DictReader(f):
            key = (t["Linguagem"], t["Exercicio"], t["Modelo"], t["Temperatura"], t["Amostra"])
            r = rows.get(key)
            if r is None or r["Returncode"] != "-1":
                continue
            novo = dict(r, Passou=t["Passou"], Returncode=t["Returncode"], Erro=t["Erro"],
                        Tempo_Teste_s=t["Tempo_Teste_s"])
            novo["Retestado"] = "True"
            mudaram += t["Returncode"] != "-1"
            rows[key] = novo
            aplicados += 1
    print(f"Retestes aplicados ({path}): {aplicados} amostras; {mudaram} deixaram de ser timeout")


def to_int(v):
    try:
        return int(float(v))
    except (TypeError, ValueError):
        return None


def classify(r, args):
    """Amostras antigas não têm contagem de tokens: nelas, 'Resposta vazia' (-4) é truncamento
    (o raciocínio <think> não terminou). Nas novas, o limite atingido decide."""
    if r["Passou"] == "True":
        return "passou"
    rc, erro = r["Returncode"], r.get("Erro") or ""
    if rc == "-5" or REPEAT_LIMIT in erro:
        return "loop"
    tok_p, tok_g = to_int(r.get("Tokens_Prompt")), to_int(r.get("Tokens_Gerados"))
    if tok_g is not None:
        no_limite = (tok_g >= args.max_tokens - args.margem
                     or (tok_p is not None and tok_p + tok_g >= args.num_ctx - args.margem))
        if no_limite:
            return "truncado"
        if rc == "-4":
            return "resposta_vazia"
    elif rc == "-4":
        return "truncado"
    if PROSA.search(erro):
        return "texto_sem_codigo"
    if rc == "-1":
        return "timeout_teste"
    if COMPILACAO.search(erro):
        return "erro_compilacao"
    return "falha_teste"


def load(arquivos):
    rows, infra, header, dups = {}, {}, [], 0
    for path in arquivos:
        with open(path, newline="", encoding="utf-8") as f:
            reader = csv.DictReader(f)
            header += [c for c in reader.fieldnames if c not in header]
            for r in reader:
                key = (r["Linguagem"], r["Exercicio"], r["Modelo"], r["Temperatura"], r["Amostra"])
                if is_infra(r):
                    infra.setdefault(key, r)
                elif key in rows:
                    dups += 1
                else:
                    rows[key] = r
    pendentes = [k for k in infra if k not in rows]
    return rows, header, dups, pendentes


# ==============================================================================
# AGREGAÇÃO E FORMATAÇÃO
# ==============================================================================
def agregar(entradas, n):
    """Soma os exercícios completos (com as n amostras); os incompletos ficam de fora."""
    a = {"ex": 0, "am": 0, "acertos": 0, "ex_pass": 0, "ex_todos_trunc": 0, "ex_validos_pass": 0,
         "cats": collections.Counter(), "tokens": [], "tokens_pass": [], "bleu": [], "tempo": [], "tps": []}
    for e in entradas:
        if e["k"] != n:
            continue
        c = e["cats"]
        a["ex"] += 1
        a["am"] += n
        a["acertos"] += c["passou"]
        a["ex_pass"] += c["passou"] > 0
        a["cats"].update(c)
        if c["truncado"] == n:
            a["ex_todos_trunc"] += 1
        else:
            a["ex_validos_pass"] += c["passou"] > 0
        a["tokens"] += e["tokens"]
        a["tokens_pass"] += e["tokens_pass"]
        a["bleu"] += e["bleu"]
        a["tempo"] += e["tempo"]
        a["tps"] += e["tps"]
    return a


def media(xs):
    return sum(xs) / len(xs) if xs else None


def num(x, casas, sinal=False):
    if x is None:
        return "—"
    return (f"{x:+.{casas}f}" if sinal else f"{x:.{casas}f}").replace(".", SEP_DEC)


def pct(a, b):
    return num(100 * a / b, 1) if b else "—"


def fmt_p(p):
    return f"<0{SEP_DEC}001" if p < 0.001 else num(p, 3)


# ==============================================================================
# TESTES ESTATÍSTICOS (pareados, bicaudais; só biblioteca padrão)
# ==============================================================================
def postos(valores):
    """Postos médios: valores empatados recebem a média dos postos que ocupariam."""
    ordem = sorted(range(len(valores)), key=lambda i: valores[i])
    r = [0.0] * len(valores)
    i = 0
    while i < len(ordem):
        j = i
        while j + 1 < len(ordem) and valores[ordem[j + 1]] == valores[ordem[i]]:
            j += 1
        for k in range(i, j + 1):
            r[ordem[k]] = (i + j) / 2 + 1
        i = j + 1
    return r


def wilcoxon(difs):
    """Wilcoxon signed-rank bicaudal, descartando diferenças nulas. Exato (distribuição das
    somas de postos sob troca de sinais, já com os empates) até 50 diferenças; acima disso,
    aproximação normal com correção de continuidade. Devolve (p, r): r é a correlação
    rank-biserial pareada (> 0: o primeiro grupo é maior)."""
    d = [x for x in difs if abs(x) > 1e-12]
    if not d:
        return 1.0, 0.0
    r = postos([abs(x) for x in d])
    w_pos, total = sum(ri for ri, x in zip(r, d) if x > 0), sum(r)
    rbis = (2 * w_pos - total) / total
    if len(d) <= 50:
        r2 = [int(round(2 * ri)) for ri in r]  # postos médios são múltiplos de 0,5
        dist = [1.0] + [0.0] * sum(r2)
        for ri in r2:  # cada posto entra na soma positiva com probabilidade 1/2
            for s in range(len(dist) - 1, -1, -1):
                dist[s] = 0.5 * dist[s] + (0.5 * dist[s - ri] if s >= ri else 0.0)
        w2 = int(round(2 * w_pos))
        p = 2 * min(sum(dist[:w2 + 1]), sum(dist[w2:]))
    else:
        z = max(abs(w_pos - total / 2) - 0.5, 0) / math.sqrt(sum(ri * ri for ri in r) / 4)
        p = math.erfc(z / math.sqrt(2))
    return min(1.0, p), rbis


def mcnemar(so_a, so_b):
    """McNemar exato bicaudal: binomial (p = 0,5) sobre os pares discordantes."""
    m = so_a + so_b
    if m == 0:
        return 1.0
    return min(1.0, 2 * sum(math.comb(m, i) for i in range(min(so_a, so_b) + 1)) / 2 ** m)


def holm(ps):
    """p-valores ajustados por Holm-Bonferroni, na ordem original."""
    ordem = sorted(range(len(ps)), key=lambda i: ps[i])
    ajust, maior = [0.0] * len(ps), 0.0
    for pos, i in enumerate(ordem):
        maior = max(maior, min(1.0, (len(ps) - pos) * ps[i]))
        ajust[i] = maior
    return ajust


def tabela(id_, titulo, cab, linhas, nota="", n_texto=1):
    return {"id": id_, "titulo": titulo, "cab": cab, "linhas": linhas, "nota": nota, "n_texto": n_texto}


# ==============================================================================
# SAÍDA: TERMINAL, CSV E LATEX
# ==============================================================================
def render_texto(t):
    if not t["linhas"]:
        return f"\n{t['titulo']}\n(sem dados)"
    larg = [max(len(str(x)) for x in col) for col in zip(t["cab"], *t["linhas"])]

    def fmt(linha):
        return "  ".join(str(x).ljust(w) if i < t["n_texto"] else str(x).rjust(w)
                         for i, (x, w) in enumerate(zip(linha, larg)))
    sep = "-" * (sum(larg) + 2 * (len(larg) - 1))
    out = [f"\n{t['titulo']}", sep, fmt(t["cab"]), sep] + [fmt(l) for l in t["linhas"]] + [sep]
    if t["nota"]:
        out.append(t["nota"])
    return "\n".join(out)


def latex_esc(s):
    return "".join(LATEX_ESC.get(ch, ch) for ch in str(s))


def render_latex(t):
    cols = "l" * t["n_texto"] + "r" * (len(t["cab"]) - t["n_texto"])
    cab = " & ".join(latex_esc(x) for x in t["cab"]) + r" \\"
    corpo = "\n".join(" & ".join(latex_esc(x) for x in l) + r" \\" for l in t["linhas"])
    nota = f"\n\\par\\smallskip{{\\footnotesize {latex_esc(t['nota'])}}}" if t["nota"] else ""
    return (f"\\begin{{table}}[htbp]\n\\centering\n\\small\n\\caption{{{latex_esc(t['titulo'])}}}\n"
            f"\\label{{tab:{t['id']}}}\n\\begin{{tabular}}{{{cols}}}\n\\toprule\n{cab}\n\\midrule\n"
            f"{corpo}\n\\bottomrule\n\\end{{tabular}}{nota}\n\\end{{table}}\n")


def gravar(t, pasta):
    with open(os.path.join(pasta, f"{t['id']}.csv"), "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f, delimiter=";")
        w.writerow(t["cab"])
        w.writerows(t["linhas"])
    with open(os.path.join(pasta, f"{t['id']}.tex"), "w", encoding="utf-8") as f:
        f.write(render_latex(t))


# ==============================================================================
# MAIN
# ==============================================================================
def main():
    global SEP_DEC
    args = parse_args()
    n = args.n
    if args.virgula:
        SEP_DEC = ","
    rows, header, dups, pendentes = load(args.arquivos)
    if args.retestes:
        aplicar_retestes(rows, args.retestes)
        header = header + ["Retestado"]
    for r in rows.values():
        r["Categoria"] = classify(r, args)

    with open(args.saida, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=header + ["Categoria"], restval="", extrasaction="ignore")
        w.writeheader()
        for key in sorted(rows, key=lambda k: (k[:4], to_int(k[4]) or 0)):
            w.writerow(rows[key])

    print(f"Linhas duplicadas descartadas: {dups}")
    if pendentes:
        print(f"Amostras só com falha de infraestrutura (ainda pendentes): {len(pendentes)}")
    print(f"Amostras sem duplicatas gravadas em {args.saida}")

    # Rótulo do modelo: sem o prefixo "ollama/"; com a temperatura só se houver mais de uma
    temps = collections.defaultdict(set)
    for (_, _, model, temp, _) in rows:
        temps[model].add(temp)

    def rotulo(model, temp):
        base = model.split("/", 1)[1] if model.startswith("ollama/") else model
        return f"{base} (T={temp})" if len(temps[model]) > 1 else base

    # Uma entrada por (modelo, linguagem, exercício)
    dados = {}
    for (lang, slug, model, temp, amostra), r in rows.items():
        if not 1 <= (to_int(amostra) or 0) <= n:
            continue
        e = dados.setdefault((rotulo(model, temp), lang, slug),
                             {"k": 0, "cats": collections.Counter(), "tokens": [], "tokens_pass": [], "bleu": [],
                              "tempo": [], "tps": []})
        cat = r["Categoria"]
        e["k"] += 1
        e["cats"][cat] += 1
        tok = to_int(r.get("Tokens_Gerados"))
        if tok is not None:
            e["tokens"].append(tok)
            if cat == "passou":
                e["tokens_pass"].append(tok)
        try:
            t_gen = float(r.get("Tempo_Geracao_s") or "")
        except ValueError:
            t_gen = None
        if t_gen is not None and t_gen > 0:
            e["tempo"].append(t_gen)
            if tok:
                e["tps"].append(tok / t_gen)
        try:
            e["bleu"].append(float(r["BLEU"]))  # vazio = amostra sem código
        except (TypeError, ValueError):
            pass

    modelos = list(dict.fromkeys(m for (m, _, _) in dados))  # ordem dos arquivos
    presentes = {l for (_, l, _) in dados}
    langs = [l for l in LANG_ORDER if l in presentes] + sorted(presentes - set(LANG_ORDER))
    grupos = [(p, [l for l in langs if PARADIGMA.get(l) == p]) for p in ("OO", "FP")]
    grupos = [(p, ls) for p, ls in grupos if ls]
    par = dict(grupos)
    oo_fp = "OO" in par and "FP" in par  # colunas de diferença só com os dois paradigmas

    def agg(ms=None, ls=None, slugs=None):
        """Agrega os modelos ms, linguagens ls e exercícios slugs (None = todos)."""
        return agregar([e for (m, l, s), e in dados.items()
                        if (ms is None or m in ms) and (ls is None or l in ls)
                        and (slugs is None or s in slugs)], n)

    def nome(l):
        return LANG_NOME.get(l, l)

    # Métricas: (rótulo, valor a partir da agregação, casas decimais); a primeira é a principal
    metricas = [(f"pass@{n}", lambda a: 100 * a["ex_pass"] / a["ex"] if a["ex"] else None, 1),
                ("BLEU", lambda a: media(a["bleu"]), 3)]
    if args.pass1:
        metricas.insert(1, ("pass@1", lambda a: 100 * a["acertos"] / a["am"] if a["am"] else None, 1))
    principal = metricas[0]

    # Linhas em ordem de desempenho: modelos pelo pass@N geral (desempate pelo pass@1), do melhor
    # para o pior. Vale para todas as tabelas com um modelo por linha ou coluna, e nas comparações
    # par a par o lado A é sempre o melhor. As colunas de linguagem mantêm a ordem fixa.
    def desempenho(a):
        return (principal[1](a) or -1, 100 * a["acertos"] / a["am"] if a["am"] else -1)

    modelos.sort(key=lambda m: desempenho(agg([m])), reverse=True)

    def por_desempenho(ls):
        return sorted(ls, key=lambda l: desempenho(agg(None, [l])), reverse=True)

    def vals(a):
        return [num(f(a), c) for _, f, c in metricas]

    def delta(a1, a2, met):
        _, f, c = met
        v1, v2 = f(a1), f(a2)
        return num(v1 - v2, c, sinal=True) if v1 is not None and v2 is not None else "—"

    def cab_paradigmas():
        return [f"{p} {nm}" for p, _ in grupos for nm, _, _ in metricas]

    nota_metricas = (f"pass@{n} (%): share of exercises with at least one of the {n} samples passing all tests. "
                     + ("pass@1 (%): share of samples passing all tests. " if args.pass1 else "")
                     + "BLEU: mean over the samples that produced code. "
                     "Only exercises with all samples completed are counted (Table S1).")
    nota_delta = f"Δ: difference in percentage points for pass@{n}" + (" and pass@1" if args.pass1 else "") + "."

    tabelas = []

    # S1. Cobertura (impressa primeiro: mostra o que já entrou nos cálculos)
    linhas = []
    for m in modelos:
        linha = [m]
        for l in langs:
            ks = [e["k"] for (mm, ll, _), e in dados.items() if mm == m and ll == l]
            comp = sum(k == n for k in ks)
            linha.append("—" if not ks else str(comp) + (f" (+{len(ks) - comp})" if len(ks) > comp else ""))
        linhas.append(linha)
    tabelas.append(tabela("tabS1_coverage", "Table S1. Completed exercises per model and language",
                          ["Model"] + [nome(l) for l in langs], linhas,
                          f"Exercises with all {n} samples; in parentheses, exercises still incomplete "
                          "(left out of every table). Exercises missing from a language track do not appear."))

    # 1. Panorama: modelo x linguagem, uma linha por métrica
    linhas = []
    for m in modelos:
        for nm, f, c in metricas:
            linhas.append([m, nm] + [num(f(agg([m], [l])), c) for l in langs] + [num(f(agg([m])), c)])
    tabelas.append(tabela("tab1_overall", "Table 1. Overall code generation results",
                          ["Model", "Metric"] + [nome(l) for l in langs] + ["Overall"], linhas,
                          nota_metricas, n_texto=2))

    # 2. RQ1: OO vs. FP (todos os modelos e linguagens de cada paradigma)
    linhas = []
    for p, ls in grupos:
        a = agg(None, ls)
        linhas.append([PARADIGMA_NOME[p], ", ".join(nome(l) for l in ls), str(a["ex"])] + vals(a))
    if oo_fp:
        a_oo, a_fp = agg(None, par["OO"]), agg(None, par["FP"])
        linhas.append(["Δ (OO − FP)", "", ""] + [delta(a_oo, a_fp, met) for met in metricas])
    tabelas.append(tabela("tab2_paradigm", "Table 2. Code generation results by programming paradigm",
                          ["Paradigm", "Languages", "Runs"] + [nm for nm, _, _ in metricas], linhas,
                          "Pooled over all models. Runs: model × language × exercise combinations. "
                          f"{nota_delta} {nota_metricas}", n_texto=2))

    # 3. RQ2: dificuldade x paradigma (todos os modelos)
    cab = ["Difficulty", "Exercises"] + cab_paradigmas()
    if oo_fp:
        cab += [f"Δ {nm} (OO − FP)" for nm, _, _ in metricas]
    linhas = []
    for b, ss in list(BLOCOS.items()) + [("All", None)]:
        ap = {p: agg(None, ls, None if ss is None else set(ss)) for p, ls in grupos}
        linha = [b, str(len(ss if ss is not None else ORDEM_EX))]
        for p, _ in grupos:
            linha += vals(ap[p])
        if oo_fp:
            linha += [delta(ap["OO"], ap["FP"], met) for met in metricas]
        linhas.append(linha)
    tabelas.append(tabela("tab3_difficulty", "Table 3. Code generation results by exercise difficulty", cab,
                          linhas, "Pooled over all models. Exercises: per language, in each difficulty block "
                          f"(Exercism difficulty averaged across tracks). {nota_delta} {nota_metricas}"))

    # 4. RQ3: modelos dentro de cada paradigma
    nm0, f0, c0 = principal
    cab = ["Model"] + cab_paradigmas() + [f"Overall {nm}" for nm, _, _ in metricas]
    if oo_fp:
        cab.append(f"Δ {nm0} (OO − FP)")
    cab.append(f"SD {nm0} across languages")
    linhas = []
    for m in modelos:
        ap = {p: agg([m], ls) for p, ls in grupos}
        linha = [m]
        for p, _ in grupos:
            linha += vals(ap[p])
        linha += vals(agg([m]))
        if oo_fp:
            linha.append(delta(ap["OO"], ap["FP"], principal))
        vs = [v for v in (f0(agg([m], [l])) for l in langs) if v is not None]
        linha.append(num(statistics.stdev(vs), c0) if len(vs) > 1 else "—")
        linhas.append(linha)
    tabelas.append(tabela("tab4_llms", "Table 4. Code generation results across LLMs", cab, linhas,
                          f"SD: standard deviation of {nm0} across the languages (lower = more consistent). "
                          f"{nota_delta} {nota_metricas}"))

    # 5. RQ4: tamanho do modelo x paradigma (modelos do mesmo tamanho somados)
    tam_arg = {}
    for item in args.tamanho:
        k, _, v = item.partition("=")
        tam_arg[k[len("ollama/"):] if k.startswith("ollama/") else k] = float(v)

    def tamanho(m):
        base = m.split(" (T=")[0]
        if base in tam_arg:
            return tam_arg[base]
        r = re.search(r"(\d+(?:\.\d+)?)b(?![a-z0-9])", base.split(":", 1)[1] if ":" in base else "", re.I)
        return float(r.group(1)) if r else None

    por_tam = {}  # única tabela em ordem de tamanho, não de desempenho: é o eixo da RQ4
    for m in sorted(modelos, key=lambda m: (tamanho(m) is None, tamanho(m) or 0)):
        por_tam.setdefault(tamanho(m), []).append(m)
    linhas = []
    for t, ms in por_tam.items():
        linha = [f"{t:g}B" if t is not None else "?", ", ".join(ms)]
        for p, ls in grupos:
            linha += vals(agg(ms, ls))
        linhas.append(linha + vals(agg(ms)))
    nota = "Size: billions of parameters, read from the Ollama tag; models of the same size are pooled. "
    if None in por_tam:
        nota += "?: size not found in the name (use --tamanho). "
    tabelas.append(tabela("tab5_size", "Table 5. Code generation results by model size",
                          ["Size", "Models"] + cab_paradigmas() + [f"Overall {nm}" for nm, _, _ in metricas],
                          linhas, nota + nota_metricas, n_texto=2))

    # 6. RQ5: linguagens dentro do paradigma (todos os modelos)
    linhas = []
    for p, ls in grupos:
        ap = agg(None, ls)
        for l in por_desempenho(ls):
            a = agg(None, [l])
            linhas.append([p, nome(l)] + vals(a) + [delta(a, ap, principal)])
        linhas.append([p, f"All {p}"] + vals(ap) + [""])
    tabelas.append(tabela("tab6_languages", "Table 6. Code generation results across programming languages",
                          ["Paradigm", "Language"] + [nm for nm, _, _ in metricas] + [f"Δ {nm0} vs. paradigm"],
                          linhas, f"Pooled over all models. Δ: language minus its paradigm, in percentage "
                          f"points. {nota_metricas}", n_texto=2))

    # 7 a 9. Testes estatísticos pareados (só exercícios completos)
    slugs_todos = sorted({s for (_, _, s) in dados})

    def completo(m, l, s):
        e = dados.get((m, l, s))
        return e if e and e["k"] == n else None

    def s_p1(e):
        return e["cats"]["passou"] / n

    def s_pk(e):
        return float(e["cats"]["passou"] > 0)

    def pares_paradigma(ms, slugs):
        """Unidade = (modelo, exercício); a nota de cada paradigma é a média das suas linguagens."""
        pares = []
        for m in ms:
            for s in slugs:
                oo = [e for e in (completo(m, l, s) for l in par["OO"]) if e]
                fp = [e for e in (completo(m, l, s) for l in par["FP"]) if e]
                if oo and fp:
                    pares.append((media([s_p1(e) for e in oo]), media([s_p1(e) for e in fp]),
                                  media([s_pk(e) for e in oo]), media([s_pk(e) for e in fp])))
        return pares

    def v_p1(a):
        return 100 * a["acertos"] / a["am"] if a["am"] else None

    def v_pk(a):
        return 100 * a["ex_pass"] / a["ex"] if a["ex"] else None

    def linha_paradigma(rotulo, ms, slugs):
        """Médias agregadas como nas Tabelas 2 a 4; os testes usam a média por unidade.
        Devolve (linha, p pass@1, p pass@N); as colunas de Holm são preenchidas por familia_paradigma."""
        pares = pares_paradigma(ms, slugs)
        if not pares:
            return [rotulo, "0"] + ["—"] * 10, None, None
        a_oo, a_fp = agg(ms, par["OO"], set(slugs)), agg(ms, par["FP"], set(slugs))
        oo1, fp1, ook, fpk = zip(*pares)
        p1, r1 = wilcoxon([a - b for a, b in zip(oo1, fp1)])
        p5, r5 = wilcoxon([a - b for a, b in zip(ook, fpk)])
        return [rotulo, str(len(pares)), num(v_p1(a_oo), 1), num(v_p1(a_fp), 1), fmt_p(p1), "—", num(r1, 2),
                num(v_pk(a_oo), 1), num(v_pk(a_fp), 1), fmt_p(p5), "—", num(r5, 2)], p1, p5

    def familia_paradigma(escopos, corrigir=True):
        """escopos: [(rótulo, modelos, exercícios)]. Com corrigir, ajusta por Holm sobre a família."""
        res = [linha_paradigma(*e) for e in escopos]
        validos = [(linha, p1, p5) for linha, p1, p5 in res if p1 is not None]
        if corrigir and validos:
            for (linha, _, _), a1, a5 in zip(validos, holm([v[1] for v in validos]), holm([v[2] for v in validos])):
                linha[5], linha[10] = fmt_p(a1), fmt_p(a5)
        return [linha for linha, _, _ in res]

    def tabela_pareada(comparacoes):
        """comparacoes: [(rótulo, [(entrada A, entrada B) da mesma unidade])]. pass@1 pelo
        Wilcoxon e pass@N pelo McNemar; Holm sobre as comparações da lista."""
        linhas, p1s, p5s, idx = [], [], [], []
        for rotulo, pares in comparacoes:
            if not pares:
                linhas.append([rotulo, "0"] + ["—"] * 9)
                continue
            p1, r1 = wilcoxon([s_p1(a) - s_p1(b) for a, b in pares])
            so_a = sum(1 for a, b in pares if s_pk(a) > s_pk(b))
            so_b = sum(1 for a, b in pares if s_pk(b) > s_pk(a))
            p5 = mcnemar(so_a, so_b)
            linhas.append([rotulo, str(len(pares)), num(100 * media([s_p1(a) for a, _ in pares]), 1),
                           num(100 * media([s_p1(b) for _, b in pares]), 1), fmt_p(p1), "", num(r1, 2),
                           str(so_a), str(so_b), fmt_p(p5), ""])
            p1s.append(p1)
            p5s.append(p5)
            idx.append(len(linhas) - 1)
        for i, a1, a5 in zip(idx, holm(p1s), holm(p5s)):
            linhas[i][5], linhas[i][10] = fmt_p(a1), fmt_p(a5)
        return linhas

    nota_testes = ("Two-sided tests. pass@1: Wilcoxon signed-rank test (exact up to 50 non-zero differences, "
                   "normal approximation otherwise); r: matched-pairs rank-biserial correlation (> 0: first group "
                   "higher; |r| ≈ 0.1 small, 0.3 medium, 0.5 large).")
    cab_par = ["Comparison (A vs. B)", "n", "pass@1 A", "pass@1 B", "p pass@1", "p Holm pass@1", "r pass@1",
               f"pass@{n}: A only", f"pass@{n}: B only", f"p pass@{n}", f"p Holm pass@{n}"]
    nota_par = (f"pass@1 A/B: means over the units completed by both sides, so they may differ slightly from "
                f"Tables 1–6. pass@{n}: exact McNemar test on the exercises solved (≥ 1 passing sample) by only "
                "one side. ")

    def pares_linguagens(l1, l2):
        pares = [(completo(m, l1, s), completo(m, l2, s)) for m in modelos for s in slugs_todos]
        return [(x, y) for x, y in pares if x and y]

    if oo_fp:
        # "All models" é o teste principal da RQ1 (sem ajuste); por modelo e por dificuldade são famílias
        linhas = familia_paradigma([("All models", modelos, slugs_todos)], corrigir=False)
        linhas += familia_paradigma([(m, [m], slugs_todos) for m in modelos])
        linhas += familia_paradigma([(f"{b} (all models)", modelos, ss) for b, ss in BLOCOS.items()])
        tabelas.append(tabela("tab7_tests_paradigm", "Table 7. Statistical tests: OO vs. FP",
                              ["Scope", "n", "pass@1 OO", "pass@1 FP", "p pass@1", "p Holm pass@1", "r pass@1",
                               f"pass@{n} OO", f"pass@{n} FP", f"p pass@{n}", f"p Holm pass@{n}", f"r pass@{n}"],
                              linhas,
                              "Values in %, pooled as in Tables 2–4. Tests: unit = model × exercise (exercise, in "
                              "the per-model rows), comparing the mean score over the OO languages with the mean "
                              f"over the FP languages, so pass@{n} is also tested with Wilcoxon. p Holm: "
                              "Holm–Bonferroni correction within each family (the per-model rows; the per-difficulty "
                              "rows); the All models row is the primary test of RQ1 and is not adjusted. "
                              + nota_testes))

    # 8. Pares de modelos: todas as linguagens e, para a RQ3, dentro de cada paradigma
    escopos = [("All languages", langs)] + (grupos if len(grupos) > 1 else [])
    linhas = []
    for esc, ls in escopos:
        comparacoes = []
        for i, a in enumerate(modelos):
            for b in modelos[i + 1:]:
                pares = [(completo(a, l, s), completo(b, l, s)) for l in ls for s in slugs_todos]
                comparacoes.append((f"{esc}: {a} vs. {b}", [(x, y) for x, y in pares if x and y]))
        linhas += tabela_pareada(comparacoes)  # Holm dentro de cada escopo
    tabelas.append(tabela("tab8_tests_llms", "Table 8. Statistical tests: pairwise LLM comparisons", cab_par,
                          linhas,
                          "Unit: language × exercise completed by both models; the OO and FP blocks restrict the "
                          "units to the languages of each paradigm (RQ3). p Holm: Holm–Bonferroni correction "
                          "within each block. Rows comparing models of different sizes are the size contrasts of "
                          "RQ4. " + nota_par + nota_testes))

    # 9. Linguagens dentro de cada paradigma (RQ5) e pares OO/FP do mesmo ecossistema
    linhas = []
    for p, ls in grupos:
        ls = por_desempenho(ls)  # o lado A é sempre a linguagem com melhor pass@N
        linhas += tabela_pareada([(f"{p}: {nome(l1)} vs. {nome(l2)}", pares_linguagens(l1, l2))
                                  for i, l1 in enumerate(ls) for l2 in ls[i + 1:]])
    ecos = [(e, l1, l2) for e, l1, l2 in ECOSSISTEMAS if l1 in presentes and l2 in presentes]
    if ecos:
        linhas += tabela_pareada([(f"{e}: {nome(l1)} (OO) vs. {nome(l2)} (FP)", pares_linguagens(l1, l2))
                                  for e, l1, l2 in ecos])
    tabelas.append(tabela("tab9_tests_languages",
                          "Table 9. Statistical tests: languages within each paradigm and same-ecosystem pairs",
                          cab_par, linhas,
                          "Unit: model × exercise completed in both languages. p Holm: Holm–Bonferroni correction "
                          "within each paradigm and, separately, over the same-ecosystem pairs (.NET: C# vs. F#; "
                          "JVM: Java vs. Clojure), which isolate the paradigm under a shared runtime. "
                          + nota_par + nota_testes))

    # 10 e 11. RQ4 dentro de uma família: mesmo nome no Ollama em tamanhos diferentes (ex.:
    # qwen2.5-coder:7b/14b/32b). Ao contrário da Tabela 5, o tamanho é a única diferença entre as linhas.
    def familia(m):
        return m.split(" (T=")[0].split(":", 1)[0]

    familias = collections.defaultdict(list)
    for m in modelos:
        if tamanho(m) is not None:
            familias[familia(m)].append(m)
    familias = {fam: sorted(ms, key=tamanho) for fam, ms in familias.items()
                if len({tamanho(m) for m in ms}) > 1}
    if familias:
        cab = ["Family", "Size"] + cab_paradigmas() + [f"Overall {nm}" for nm, _, _ in metricas]
        if oo_fp:
            cab.append(f"Δ {nm0} (OO − FP)")
        cab.append(f"Δ Overall {nm0} vs. previous size")
        linhas = []
        for fam, ms in familias.items():
            anterior = None
            for m in ms:
                ap = {p: agg([m], ls) for p, ls in grupos}
                a = agg([m])
                linha = [fam, f"{tamanho(m):g}B"]
                for p, _ in grupos:
                    linha += vals(ap[p])
                linha += vals(a)
                if oo_fp:
                    linha.append(delta(ap["OO"], ap["FP"], principal))
                linha.append(delta(a, anterior, principal) if anterior else "")
                linhas.append(linha)
                anterior = a
        tabelas.append(tabela("tab10_size_family",
                              "Table 10. Code generation results by model size within a model family", cab, linhas,
                              "Family: the same model in different sizes (same Ollama name), so the rows differ only "
                              "in the number of parameters. Size: billions of parameters, read from the Ollama tag. "
                              f"Δ vs. previous size: change in Overall {nm0} from the next smaller size, in "
                              f"percentage points. {nota_delta} {nota_metricas}", n_texto=2))

        # Todos os pares de tamanhos de cada família; o lado A é sempre o maior (r > 0: o maior é melhor)
        escopos_tam = [("All languages", langs)] + (grupos if len(grupos) > 1 else [])
        linhas = []
        for fam, ms in familias.items():
            desc = ms[::-1]
            for esc, ls in escopos_tam:
                comparacoes = []
                for i, a in enumerate(desc):
                    for b in desc[i + 1:]:
                        pares = [(completo(a, l, s), completo(b, l, s)) for l in ls for s in slugs_todos]
                        comparacoes.append((f"{fam}, {esc}: {tamanho(a):g}B vs. {tamanho(b):g}B",
                                            [(x, y) for x, y in pares if x and y]))
                linhas += tabela_pareada(comparacoes)  # Holm dentro de cada família e escopo
        tabelas.append(tabela("tab11_tests_size", "Table 11. Statistical tests: model sizes within a model family",
                              cab_par, linhas,
                              "A: the larger model. Unit: language × exercise completed by both sizes; the OO and "
                              "FP blocks restrict the units to the languages of each paradigm. p Holm: "
                              "Holm–Bonferroni correction within each block (family × scope), so it may differ from "
                              "the same pair in Table 8. " + nota_par + nota_testes))

    # S2. Desfechos das amostras por modelo e paradigma
    escopos = (grupos + [("All", langs)]) if len(grupos) > 1 else [("All", langs)]
    aggs = [(m, p, agg([m], ls)) for m in modelos for p, ls in escopos]
    cats = [c for c in CATEGORIAS if any(a["cats"][c] for _, _, a in aggs)]
    linhas = [[m, p, str(a["am"])] + [pct(a["cats"][c], a["am"]) for c in cats] + [num(media(a["tokens"]), 0)]
              for m, p, a in aggs if a["am"]]
    tabelas.append(tabela("tabS2_outcomes", "Table S2. Sample outcomes (%) per model and paradigm",
                          ["Model", "Paradigm", "Samples"] + [ROTULO_CAT[c] for c in cats] + ["Tokens (mean)"],
                          linhas,
                          f"Truncated: reached the {args.max_tokens}-token limit. No code block: answer without a "
                          "closed code block. Loop: generation aborted by Ollama for repetition. Tokens: mean "
                          "over the samples with a recorded count.", n_texto=2))

    # S3. Sensibilidade ao limite de tokens
    linhas = []
    for m in modelos:
        for l in langs:
            a = agg([m], [l])
            trunc = a["cats"]["truncado"]
            if not trunc:
                continue
            linhas.append([m, nome(l), pct(trunc, a["am"]), str(a["ex_todos_trunc"]),
                           pct(a["ex_pass"], a["ex"]), pct(a["ex_validos_pass"], a["ex"] - a["ex_todos_trunc"]),
                           pct(a["acertos"], a["am"] - trunc), num(media(a["tokens_pass"]), 0)])
    tabelas.append(tabela("tabS3_truncation", "Table S3. Sensitivity to the token limit",
                          ["Model", "Language", "Truncated (%)", "Fully truncated exercises", f"pass@{n} (%)",
                           f"pass@{n} w/o fully truncated (%)", "pass@1 among non-truncated (%)",
                           "Tokens of passing samples (mean)"], linhas,
                          "Only combinations with at least one truncated sample. Tokens: only for samples "
                          "recorded after the token count was added.", n_texto=2))

    # S5. Custo de geração: tempo de parede por amostra, tokens e vazão. Medianas, porque os nós
    # do cluster eram compartilhados e de tamanhos diferentes (há amostras de horas num nó lotado).
    def mediana(xs):
        return statistics.median(xs) if xs else None

    linhas = []
    for m, p, a in aggs:
        if not a["am"]:
            continue
        horas = sum(a["tempo"]) / 3600
        linhas.append([m, p, str(a["am"]), num(mediana(a["tempo"]), 0), num(media(a["tempo"]), 0),
                       num(mediana(a["tokens"]), 0), num(mediana(a["tps"]), 2), num(horas, 1),
                       num(horas / a["acertos"], 2) if a["acertos"] else "—"])
    tabelas.append(tabela("tabS5_cost", "Table S5. Generation cost per model and paradigm",
                          ["Model", "Paradigm", "Samples", "Time (s, median)", "Time (s, mean)",
                           "Tokens (median)", "Tokens/s (median)", "Total time (h)", "Hours per passing sample"],
                          linhas,
                          "Time: wall-clock duration of each generation request (prompt processing and output), "
                          "on CPU-only nodes shared with other jobs and with different core counts, so it "
                          "depends on the node as well as on the model; medians are less affected by overloaded "
                          "nodes. The first request of each job also includes loading the model. Tokens: "
                          "generated tokens, only for samples recorded after the token count was added. "
                          "Tokens/s: generated tokens divided by time, per sample. Hours per passing sample: "
                          "total generation time divided by the number of passing samples.", n_texto=2))

    # S4. Acertos por exercício, uma tabela por linguagem
    for l in langs:
        slugs = [s for s in ORDEM_EX if any((m, l, s) in dados for m in modelos)]
        slugs += sorted({s for (_, ll, s) in dados if ll == l} - set(slugs))
        linhas = []
        for s in slugs:
            linha = [BLOCO_DE.get(s, "?"), s]
            for m in modelos:
                e = dados.get((m, l, s))
                if not e:
                    linha.append("—")
                    continue
                c = e["cats"]
                linha.append(f"{c['passou']}/{e['k']}" + ("†" if c["truncado"] else "")
                             + ("*" if e["k"] < n else ""))
            linhas.append(linha)
        tabelas.append(tabela(f"tabS4_{l}", f"Table S4. Passing samples per exercise in {nome(l)}",
                              ["Difficulty", "Exercise"] + modelos, linhas,
                              "† at least one truncated sample; * incomplete exercise; — no data.", n_texto=2))

    for t in tabelas:
        print(render_texto(t))
    if args.tabelas:
        os.makedirs(args.tabelas, exist_ok=True)
        for t in tabelas:
            gravar(t, args.tabelas)
        print(f"\nTabelas gravadas em {args.tabelas}/ (.csv e .tex)")


if __name__ == "__main__":
    main()
