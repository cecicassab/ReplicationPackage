#!/bin/bash
# Tabelas com todos os modelos do estudo, menos o DeepSeek-R1 70B (deixado de fora: não houve
# tempo de completar as gerações). Inclui a RQ4: qwen2.5-coder 7B, 14B e 32B (Tabelas 5, 10 e 11).
# As tabelas vão para tabelas_sem_70b/ e as amostras sem duplicatas para
# amostras_dedup_sem_70b.csv, sem sobrescrever as outras análises.
#
# Uso:   ./tabelas_sem_70b.sh [opções do analisar_resultados.py]
# Ex.:   ./tabelas_sem_70b.sh --pass1 --virgula
# Para usar outra pasta de CSVs (ex.: no repositório público), passe RESULTADOS_DIR:
#        RESULTADOS_DIR=../data/results ./tabelas_sem_70b.sh --pass1
cd "$(dirname "$0")" || exit 1

DIR_RES="${RESULTADOS_DIR:-.}"
ARQUIVOS=$(ls "$DIR_RES"/resultados_*_amostras.csv 2>/dev/null | grep -v "deepseek-r1_70b")
if [ -z "$ARQUIVOS" ]; then
    echo "Nenhum CSV resultados_*_amostras.csv encontrado em $DIR_RES"
    exit 1
fi
echo "Arquivos incluídos:"
echo "$ARQUIVOS" | sed 's/^/  /'

# Reteste das amostras com timeout (retestar_timeouts.py), se já existir
RETESTES=()
if [ -f "$DIR_RES/retestes.csv" ]; then
    RETESTES=(--retestes "$DIR_RES/retestes.csv")
    echo "Aplicando $DIR_RES/retestes.csv"
fi

# shellcheck disable=SC2086
python analisar_resultados.py $ARQUIVOS --tabelas tabelas_sem_70b --saida amostras_dedup_sem_70b.csv "${RETESTES[@]}" "$@"
