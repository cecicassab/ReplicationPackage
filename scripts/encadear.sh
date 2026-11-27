#!/bin/bash
# Cria uma cadeia de N jobs: cada um só começa quando o anterior termina (por walltime
# ou não). Roda no LOGIN NODE (não precisa de qsub dentro do nó de cálculo).
# Os jobs que sobrarem depois da conclusão saem em segundos (veja o STOP_FILE).
#
# Uso:   ./encadear.sh <N_JOBS> [opções do qsub]
# Ex.:   ./encadear.sh 8 -v MODEL=deepseek-r1:32b,N_SAMPLES=5,LANGS=python:elixir:clojure
#        ./encadear.sh 8 -l nodes=1:ppn=8,mem=40gb,walltime=48:00:00 -v LANGS=csharp:fsharp:java
#
# Para estender uma cadeia que já existe (jobs na fila contam no limite de memória por
# usuário da high_mem, então é melhor ir acrescentando jobs aos poucos), passe o ID do
# último job dela em DEPOIS:
#        DEPOIS=1281096.cluster.localdomain ./encadear.sh 2 -v MODEL=deepseek-r1:32b,N_SAMPLES=5,LANGS=elixir
cd "$(dirname "$0")" || exit 1
N=${1:?Uso: ./encadear.sh <N_JOBS> [opções do qsub]}
shift

PREV="${DEPOIS:-}"
for i in $(seq 1 "$N"); do
    if [ -z "$PREV" ]; then
        JOB=$(qsub "$@" submeter_tcc.sh)
    else
        JOB=$(qsub -W depend=afterany:"$PREV" "$@" submeter_tcc.sh)
    fi
    if [ $? -ne 0 ] || [ -z "$JOB" ]; then
        echo "Falha ao submeter o job $i: $JOB"
        break
    fi
    echo "[$i/$N] $JOB"
    PREV="$JOB"
done
echo "Para cancelar a cadeia: qdel <ids acima>  |  Para ver: qstat -u $USER"
