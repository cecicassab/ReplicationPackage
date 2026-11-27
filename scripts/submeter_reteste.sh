#!/bin/bash

#PBS -q high_mem
#PBS -N tcc_reteste
#PBS -l nodes=1:ppn=4,mem=25gb,walltime=168:00:00
#PBS -m n
#PBS -j oe

# ------------------------------------------------------------------------------
# Reteste das amostras com timeout nos testes (retestar_timeouts.py). Não usa o Ollama.
# Submeta fixando um nó que não esteja sobrecarregado (confira com pbsnodes -aSj):
#   qsub -l nodes=c23:ppn=4,mem=25gb,walltime=168:00:00 submeter_reteste.sh
# Variáveis opcionais (via -v; separe listas com ':'):
#   TIMEOUT_RETESTE=1200   LANGS=java:csharp   MODELOS='qwen2\.5-coder'
# É retomável: se o job acabar no walltime, submeta de novo e ele continua de onde parou.
# Só um reteste por vez (todos gravam no mesmo retestes.csv).
# ------------------------------------------------------------------------------
cd "$PBS_O_WORKDIR" || exit 1
export HOME="$(getent passwd "$(id -un)" | cut -d: -f6)"

exec > "reteste_${PBS_JOBID}.log" 2>&1
echo "=== [$(date)] Job $PBS_JOBID | Nó: $(hostname) ==="

LOCK="rodando_reteste.lock"
if [ -f "$LOCK" ] && [ -z "$(find "$LOCK" -mmin +5)" ]; then
    echo "=== Outro reteste em execução (job $(cat "$LOCK")). Saindo. ==="
    exit 0
fi
echo "$PBS_JOBID" > "$LOCK"
( while sleep 60; do touch "$LOCK"; done ) &
HEARTBEAT_PID=$!
disown "$HEARTBEAT_PID"
limpar() {
    kill "$HEARTBEAT_PID" 2>/dev/null
    [ "$(cat "$LOCK" 2>/dev/null)" = "$PBS_JOBID" ] && rm -f "$LOCK"
    timeout -k 10 60 dotnet build-server shutdown > /dev/null 2>&1
    echo "=== [$(date)] Fim ==="
}
trap limpar EXIT

[ -d "$HOME/repos_exercism" ] || { echo "ERRO: $HOME/repos_exercism não encontrado"; exit 1; }
export BASE_REPOS_DIR="$HOME/repos_exercism"

source /etc/profile.d/modules.sh
if [ -n "$PBS_NODEFILE" ] && [ -s "$PBS_NODEFILE" ]; then
    export N_CPUS=$(wc -l < "$PBS_NODEFILE")
else
    export N_CPUS=${PBS_NUM_PPN:-4}
fi
export TEST_CPUS=$(( N_CPUS > 4 ? 4 : N_CPUS ))
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.local/bin:$PATH"
if [ -s "$HOME/.sdkman/bin/sdkman-init.sh" ]; then
    source "$HOME/.sdkman/bin/sdkman-init.sh"
fi
source "$HOME/miniconda3/bin/activate" tcc
echo "N_CPUS=$N_CPUS | TEST_CPUS=$TEST_CPUS"

ARGS=(resultados_*_amostras.csv --timeout "${TIMEOUT_RETESTE:-1200}")
# shellcheck disable=SC2206
[ -n "$LANGS" ] && ARGS+=(--langs ${LANGS//[:+]/ })
[ -n "$MODELOS" ] && ARGS+=(--modelos "$MODELOS")

# Python em segundo plano + wait: o SIGTERM do walltime é tratado na hora
python retestar_timeouts.py "${ARGS[@]}" &
PY_PID=$!
trap 'echo "=== SIGTERM recebido (walltime?) ==="; kill $PY_PID 2>/dev/null; wait $PY_PID 2>/dev/null; exit 143' TERM INT
wait $PY_PID
echo "=== retestar_timeouts.py terminou com rc=$? ==="
