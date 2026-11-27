#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Reteste das amostras cujos testes estouraram o tempo (Returncode -1).

Parte desses timeouts veio de nós sobrecarregados (ex.: c24), não do código gerado. Este script
roda de novo os testes do MESMO código salvo (solucao_vN.<ext>), sem gerar nada, com um limite
maior e do mesmo jeito que o main_eval.py (cópia isolada do exercício, sem .meta, testes
reativados). Os CSVs originais não são alterados: os resultados vão para retestes.csv, que o
analisar_resultados.py aplica por cima com --retestes (o tabelas_principais.sh faz isso sozinho
se o arquivo existir).

Seleciona a mesma linha que a análise usa (a primeira válida de cada amostra, na ordem dos
arquivos). Amostras duplicadas ficam de fora, porque o arquivo de código pode ser de outra
geração. É retomável: as amostras que já estão em retestes.csv são puladas.

Uso (rode num job, não no login node; veja submeter_reteste.sh):
    python retestar_timeouts.py resultados_*_amostras.csv --listar        # só conta
    python retestar_timeouts.py resultados_*_amostras.csv [--timeout 1200] [--langs java csharp]
"""
import argparse
import collections
import csv
import os
import re
import shutil
import sys
import tempfile
import time
import types

# O reteste não gera nada, então não precisa do litellm. Importá-lo é lento (o pacote é grande
# e, ao carregar, tenta baixar a tabela de preços da internet) e travava até o --listar no
# login node. Um módulo vazio no lugar basta para o "import litellm" do main_eval.py.
if "litellm" not in sys.modules:
    _stub = types.ModuleType("litellm")
    _stub.completion = None
    sys.modules["litellm"] = _stub

import main_eval as me  # noqa: E402

CAMPOS = ["Linguagem", "Exercicio", "Modelo", "Temperatura", "Amostra", "Arquivo_Origem",
          "Timeout_Original_s", "Passou", "Returncode", "Tempo_Teste_s", "Erro", "Timeout_Reteste_s",
          "Data"]


def parse_args():
    p = argparse.ArgumentParser(description="Reteste das amostras com timeout nos testes")
    p.add_argument("arquivos", nargs="+", help="CSVs resultados_*_amostras.csv")
    p.add_argument("--timeout", type=int, default=1200, help="Limite (s) do reteste (padrão 1200)")
    p.add_argument("--langs", nargs="+", choices=list(me.LANGUAGES), help="Só estas linguagens")
    p.add_argument("--modelos", default="", help="Regex: só modelos cujo nome casar")
    p.add_argument("--saida", default="retestes.csv")
    p.add_argument("--listar", action="store_true", help="Só lista e conta, sem testar")
    return p.parse_args()


def is_infra(r):
    return r["Returncode"] in me.RETRY_CODES and me.REPEAT_LIMIT not in (r.get("Erro") or "")


def candidatos(args):
    """Primeira linha válida de cada amostra (como na análise); devolve as que deram timeout."""
    linhas = collections.OrderedDict()
    for path in args.arquivos:
        tag = os.path.basename(path)[len("resultados_"):-len("_amostras.csv")]
        pasta = os.path.join(os.path.dirname(os.path.abspath(path)), f"resultados_{tag}_solucoes")
        with open(path, newline="", encoding="utf-8") as f:
            for r in csv.DictReader(f):
                if is_infra(r):
                    continue
                key = (r["Linguagem"], r["Exercicio"], r["Modelo"], r["Temperatura"], r["Amostra"])
                linhas.setdefault(key, []).append((r, pasta, os.path.basename(path)))
    sel, dup = [], 0
    for key, lst in linhas.items():
        r, pasta, arq = lst[0]
        if r["Returncode"] != "-1":
            continue
        if args.langs and key[0] not in args.langs:
            continue
        if args.modelos and not re.search(args.modelos, key[2]):
            continue
        if len(lst) > 1:
            dup += 1
            continue
        m = re.search(r"\((\d+)s\)", r.get("Erro") or "")
        sel.append((key, pasta, arq, m.group(1) if m else ""))
    return sel, dup


def ja_retestados(path):
    feitos = set()
    if os.path.exists(path):
        with open(path, newline="", encoding="utf-8") as f:
            for r in csv.DictReader(f):
                feitos.add((r["Linguagem"], r["Exercicio"], r["Modelo"], r["Temperatura"], r["Amostra"]))
    return feitos


def retestar(base_dir, lang, slug, code, timeout):
    ex_src = me.find_exercise(base_dir, lang, slug)
    if not ex_src:
        return None
    tmp_root = tempfile.mkdtemp(prefix=f"reteste_{lang}_{slug}_")
    try:
        ex_path = os.path.join(tmp_root, slug)
        shutil.copytree(ex_src, ex_path)
        cfg = me.read_config(ex_path)
        target = me.resolve_target(ex_path, lang, slug, cfg)
        shutil.rmtree(os.path.join(ex_path, ".meta"), ignore_errors=True)
        me.enable_tests(ex_path, lang, target)
        os.makedirs(os.path.dirname(target), exist_ok=True)
        with open(target, "w", encoding="utf-8") as f:
            f.write(code)
        return me.run_tests(lang, ex_path, timeout)
    finally:
        shutil.rmtree(tmp_root, ignore_errors=True)


def main():
    args = parse_args()
    sel, dup = candidatos(args)
    feitos = ja_retestados(args.saida)
    pend = [c for c in sel if c[0] not in feitos]

    cont = collections.Counter((c[2], c[0][0]) for c in sel)
    print(f"Amostras com timeout: {len(sel)} ({len(sel) - len(pend)} já retestadas; "
          f"{dup} duplicadas ficaram de fora)")
    for (arq, lang), k in sorted(cont.items()):
        print(f"  {arq:60s} {lang:8s} {k}")
    if args.listar or not pend:
        return

    base_dir = os.environ.get("BASE_REPOS_DIR", os.path.join(os.path.expanduser("~"), "repos_exercism"))
    for lang in sorted({c[0][0] for c in pend}):
        tool = me.LANGUAGES[lang]["cmd_test"][0]
        if not os.path.isabs(tool) and not tool.startswith("./") and shutil.which(tool) is None:
            sys.exit(f"ERRO: '{tool}' não está no PATH; impossível testar {lang}.")

    if not os.path.exists(args.saida):
        with open(args.saida, "w", newline="", encoding="utf-8") as f:
            csv.writer(f).writerow(CAMPOS)

    # Agrupa por linguagem e exercício: aproveita o cache de compilação (Gradle, NuGet, Hex)
    pend.sort(key=lambda c: (c[0][0], c[0][1], c[0][2], c[0][4]))
    passou = 0
    for i, (key, pasta, arq, t_orig) in enumerate(pend, 1):
        lang, slug, modelo, temp, amostra = key
        arq_cod = os.path.join(pasta, lang, slug, f"solucao_v{amostra}.{me.LANGUAGES[lang]['ext']}")
        print(f"[{i}/{len(pend)}] {modelo} {lang}/{slug} amostra {amostra}: ", end="", flush=True)
        if not os.path.exists(arq_cod):
            print("arquivo de código não encontrado, pulando", flush=True)
            continue
        with open(arq_cod, encoding="utf-8") as f:
            code = f.read()
        res = retestar(base_dir, lang, slug, code, args.timeout)
        if res is None:
            print(f"exercício não encontrado em {base_dir}, pulando", flush=True)
            continue
        ok, rc, t_teste, erro = res
        passou += int(ok)
        print(f"{'PASSOU' if ok else 'FALHOU'} rc={rc} teste={t_teste}s {erro[:80]}", flush=True)
        me.append_row(args.saida, [lang, slug, modelo, temp, amostra, arq, t_orig, ok, rc, t_teste,
                                   erro, args.timeout, time.strftime("%Y-%m-%d %H:%M")])
    print(f"\nRetestadas nesta execução: {len(pend)} | passaram: {passou} | resultados em {args.saida}")


if __name__ == "__main__":
    main()
