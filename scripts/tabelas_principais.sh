#!/bin/bash
# Tabelas da análise principal (RQ1, RQ2, RQ3 e RQ5): só os quatro modelos de ~30B
#   deepseek-r1:32b, qwen2.5-coder:32b, gemma2:27b, granite-code:34b-instruct-q4_K_M
# Ficam de fora os modelos da RQ4 (qwen2.5-coder:7b e :14b; a RQ4 sai de tabelas_sem_70b.sh)
# e o deepseek-r1:70b, que não chegou a ser completado.
# Com eles nas médias agrupadas, a família Qwen contaria três vezes e o efeito do paradigma
# se misturaria ao do tamanho.
#
# As tabelas vão para tabelas_principais/ e as amostras sem duplicatas para
# amostras_dedup_principais.csv, sem sobrescrever as outras análises.
#
# Uso:   ./tabelas_principais.sh [opções do analisar_resultados.py]
# Ex.:   ./tabelas_principais.sh --pass1 --virgula
# Os CSVs são procurados na pasta deste script. Para usar outra pasta (ex.: no repositório
# público), passe RESULTADOS_DIR, relativo à pasta deste script ou absoluto:
#        RESULTADOS_DIR=../data/results ./tabelas_principais.sh --pass1
cd "$(dirname "$0")" || exit 1

EXCLUIR="deepseek-r1_70b|qwen2\.5-coder_7b|qwen2\.5-coder_14b"
ESPERADOS=4
DIR_RES="${RESULTADOS_DIR:-.}"

ARQUIVOS=$(ls "$DIR_RES"/resultados_*_amostras.csv 2>/dev/null | grep -v -E "$EXCLUIR")
if [ -z "$ARQUIVOS" ]; then
    echo "Nenhum CSV resultados_*_amostras.csv encontrado em $DIR_RES"
    exit 1
fi
echo "Arquivos incluídos:"
echo "$ARQUIVOS" | sed 's/^/  /'

# Confere que entraram exatamente os quatro modelos (nome do modelo = parte antes da linguagem)
MODELOS=$(echo "$ARQUIVOS" | xargs -n1 basename | sed -E 's/^resultados_(.*)_[a-z+-]+_amostras\.csv$/\1/' | sort -u)
N_MODELOS=$(echo "$MODELOS" | wc -l)
echo "Modelos ($N_MODELOS):"
echo "$MODELOS" | sed 's/^/  /'
if [ "$N_MODELOS" -ne "$ESPERADOS" ]; then
    echo "AVISO: esperados $ESPERADOS modelos; confira a lista acima antes de usar as tabelas."
fi

# Reteste das amostras com timeout (retestar_timeouts.py), se já existir
RETESTES=()
if [ -f "$DIR_RES/retestes.csv" ]; then
    RETESTES=(--retestes "$DIR_RES/retestes.csv")
    echo "Aplicando $DIR_RES/retestes.csv"
fi

# shellcheck disable=SC2086
python analisar_resultados.py $ARQUIVOS --tabelas tabelas_principais --saida amostras_dedup_principais.csv "${RETESTES[@]}" "$@"

echo
echo "Confira na Tabela S1 que todos os modelos têm 30 exercícios em todas as linguagens"
echo "antes de usar estas tabelas no texto."
