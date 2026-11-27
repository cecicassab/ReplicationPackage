#!/bin/bash

#PBS -q high_mem
#PBS -N tcc_deepseek32b
#PBS -l nodes=1:ppn=5,mem=40gb,walltime=48:00:00
#PBS -m n
#PBS -j oe

# ------------------------------------------------------------------------------
# NÃO submeta este arquivo diretamente para rodadas longas: use ./encadear.sh,
# que cria uma cadeia de jobs (cada um começa quando o anterior termina, por
# walltime ou não) e cada job retoma de onde o anterior parou.
#
# Variáveis opcionais (via -v; separe listas com ':' em vez de espaço):
#   MODEL=deepseek-r1:32b  TEMPERATURE=0.2  N_SAMPLES=5  MAX_TOKENS=8192
#   LANGS=python:elixir:clojure     SLUGS=raindrops:series
#   TEST_TIMEOUT=900   (padrão 300 s; o Gradle do Java pode levar quase isso só para compilar)
# ------------------------------------------------------------------------------
cd "$PBS_O_WORKDIR" || exit 1

# HOME precisa ser definido ANTES de ser usado (cópia dos repositórios abaixo)
export HOME="${HOME:-/home/SEU_USUARIO}"   # ajuste se o PBS não definir HOME

# ==============================================================================
# 1. PARAMETRIZAÇÃO E ISOLAMENTO DE NOMES
# ==============================================================================
TARGET_MODEL="${MODEL:-deepseek-r1:32b}"
OLLAMA_TAG="${TARGET_MODEL#ollama/}"
MODEL_CLEAN=$(echo "$TARGET_MODEL" | tr '/:' '_')
LANGS_LIST="${LANGS//[:+]/ }"
SLUGS_LIST="${SLUGS//[:+]/ }"

# TAG identifica a "frente de trabalho" (modelo + linguagens). Cadeias com TAGs
# diferentes podem rodar em paralelo sem escrever no mesmo CSV.
TAG="${MODEL_CLEAN}_$(echo "${LANGS_LIST:-todas}" | tr ' ' '-')"
CSV_OUT="resultados_${TAG}.csv"            # sem JOBID: é isso que permite retomar
STOP_FILE="parar_${TAG}.flag"              # existe => cadeia encerrada (concluída ou falha)
LOG_EXEC="tcc_${TAG}_${PBS_JOBID}.log"
LOG_OLLAMA="ollama_${TAG}_${PBS_JOBID}.log"

# Jobs restantes da cadeia terminam aqui, sem gastar tempo de nó
if [ -f "$STOP_FILE" ]; then
    echo "[$(date)] $STOP_FILE existe: $(cat "$STOP_FILE"). Nada a fazer."
    exit 0
fi

exec > "$LOG_EXEC" 2>&1
echo "=== [$(date)] Job $PBS_JOBID | Modelo: $TARGET_MODEL | Frente: $TAG | Nó: $(hostname) ==="

parar() {   # encerra a cadeia inteira (jobs seguintes saem imediatamente)
    echo "$1 em $(date)" > "$STOP_FILE"
    echo "=== CADEIA ENCERRADA: $1 ==="
    exit 1
}

# Trava da frente: impede que duas cadeias com a mesma TAG rodem ao mesmo tempo (as duas
# gravariam no mesmo CSV e gerariam as mesmas amostras). O job ativo renova a trava a cada
# minuto; trava sem renovação há 5 min é de um job que morreu sem limpar (ex.: SIGKILL).
LOCK_FILE="rodando_${TAG}.lock"
trava_ativa() { [ -f "$LOCK_FILE" ] && [ -z "$(find "$LOCK_FILE" -mmin +5)" ]; }
for _ in $(seq 1 20); do    # espera até ~10 min a trava do job anterior expirar
    trava_ativa || break
    sleep 30
done
if trava_ativa; then
    echo "=== [$(date)] Frente $TAG já em execução pelo job $(cat "$LOCK_FILE"). Saindo. ==="
    exit 0
fi
echo "$PBS_JOBID" > "$LOCK_FILE"
sleep 5    # dois jobs iniciando juntos: só fica quem escreveu por último
if [ "$(cat "$LOCK_FILE")" != "$PBS_JOBID" ]; then
    echo "=== [$(date)] Outro job pegou a trava da frente $TAG. Saindo. ==="
    exit 0
fi
( while sleep 60; do touch "$LOCK_FILE"; done ) &
HEARTBEAT_PID=$!
disown "$HEARTBEAT_PID"   # sem o aviso "Terminated" no log quando liberar_trava o encerra
liberar_trava() {
    kill "$HEARTBEAT_PID" 2>/dev/null
    [ "$(cat "$LOCK_FILE" 2>/dev/null)" = "$PBS_JOBID" ] && rm -f "$LOCK_FILE"
}
trap liberar_trava EXIT

# ==============================================================================
# 2. REPOSITÓRIOS DE TESTE
# ==============================================================================
# Lidos direto do HOME: o main_eval.py copia cada exercício para uma pasta temporária própria
# na hora de usá-lo e nunca altera o original. Uma cópia no /tmp do nó, feita no início do job,
# era apagada pela limpeza automática do /tmp (~10 dias sem acesso), e os jobs longos pulavam
# os últimos exercícios como "não encontrados".
[ -d "$HOME/repos_exercism" ] || parar "$HOME/repos_exercism não encontrado"
export BASE_REPOS_DIR="$HOME/repos_exercism"

# ==============================================================================
# 3. VARIÁVEIS DE AMBIENTE E RECURSOS
# ==============================================================================
source /etc/profile.d/modules.sh
# module load elixir   # <- descomente/ajuste se o 'mix' não estiver no PATH

# N_CPUS = ppn realmente alocado pelo PBS (nunca passar disso, senão o job é morto)
if [ -n "$PBS_NODEFILE" ] && [ -s "$PBS_NODEFILE" ]; then
    export N_CPUS=$(wc -l < "$PBS_NODEFILE")
else
    export N_CPUS=${PBS_NUM_PPN:-5}
fi
export TEST_CPUS=$(( N_CPUS > 4 ? 4 : N_CPUS ))   # compilação dos testes (Ollama fica ocioso)

export OLLAMA_NUM_PARALLEL=1
export OLLAMA_MAX_LOADED_MODELS=1
export OLLAMA_KEEP_ALIVE="-1"
# Padrão de 5 min: carregar ~20 GB do HOME em rede às vezes passa disso
# ("timed out waiting for llama-server to start" = amostra -2)
export OLLAMA_LOAD_TIMEOUT="30m"

export OMP_NUM_THREADS=$N_CPUS
export OPENBLAS_NUM_THREADS=$N_CPUS
export MKL_NUM_THREADS=$N_CPUS
export VECLIB_MAXIMUM_THREADS=$N_CPUS
export NUMEXPR_NUM_THREADS=$N_CPUS

export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.local/bin:$PATH"

if [ -s "$HOME/.sdkman/bin/sdkman-init.sh" ]; then
    source "$HOME/.sdkman/bin/sdkman-init.sh"
fi

source "$HOME/miniconda3/bin/activate" tcc

# Porta exclusiva por job (dois jobs no mesmo nó não podem compartilhar a 11434)
JOB_NUM="${PBS_JOBID%%.*}"
JOB_NUM="${JOB_NUM//[^0-9]/}"
OLLAMA_PORT=$((20000 + 10#${JOB_NUM:-0} % 20000))
export OLLAMA_HOST="127.0.0.1:${OLLAMA_PORT}"

echo "N_CPUS=$N_CPUS | TEST_CPUS=$TEST_CPUS | afinidade: $(taskset -cp $$ 2>/dev/null)"
echo "Memória do nó: $(free -g | awk '/Mem:/ {print $2" GB total, "$7" GB disponíveis"}')"

# ==============================================================================
# 4. EXECUÇÃO
# ==============================================================================
OLLAMA_PID=""
cleanup() {
    echo "=== [$(date)] Finalizando e limpando ==="
    if [ -n "$OLLAMA_PID" ]; then
        pkill -P "$OLLAMA_PID" 2>/dev/null   # processos 'runner' filhos do ollama
        kill "$OLLAMA_PID" 2>/dev/null
    fi
    liberar_trava
    # Com timeout: num nó sobrecarregado (c24) este comando travou e o job ficou dias em R
    # depois de terminar, segurando o próximo job da cadeia (afterany)
    timeout -k 10 60 dotnet build-server shutdown > /dev/null 2>&1
    echo "=== [$(date)] Limpeza concluída ==="
}
trap cleanup EXIT

echo "=== [$(date)] Iniciando Ollama na porta $OLLAMA_PORT (Log: $LOG_OLLAMA) ==="
ollama serve > "$LOG_OLLAMA" 2>&1 &
OLLAMA_PID=$!

for _ in $(seq 1 60); do
    curl -sf "http://127.0.0.1:${OLLAMA_PORT}/api/tags" > /dev/null && break
    sleep 2
done
curl -sf "http://127.0.0.1:${OLLAMA_PORT}/api/tags" > /dev/null || parar "Ollama não subiu (veja $LOG_OLLAMA)"

# O nó de computação pode não ter internet: faça 'ollama pull' antes, no login node
ollama list | awk 'NR>1 {print $1}' | grep -qx "$OLLAMA_TAG" \
    || parar "modelo '$OLLAMA_TAG' não disponível localmente (rode 'ollama pull $OLLAMA_TAG')"

ARGS=("$TARGET_MODEL")
[ -n "$TEMPERATURE" ] && ARGS+=("$TEMPERATURE")
ARGS+=(--output "$CSV_OUT" --api_base "http://127.0.0.1:${OLLAMA_PORT}" --num_thread "$N_CPUS")
[ -n "$N_SAMPLES" ]  && ARGS+=(--n_samples "$N_SAMPLES")
[ -n "$MAX_TOKENS" ] && ARGS+=(--max_tokens "$MAX_TOKENS")
[ -n "$TEST_TIMEOUT" ] && ARGS+=(--test_timeout "$TEST_TIMEOUT")
# shellcheck disable=SC2206
[ -n "$LANGS_LIST" ] && ARGS+=(--languages $LANGS_LIST)
# shellcheck disable=SC2206
[ -n "$SLUGS_LIST" ] && ARGS+=(--slugs $SLUGS_LIST)

echo "=== [$(date)] Executando benchmark (retomando de $CSV_OUT) ==="
START_TS=$(date +%s)

# Python em segundo plano + wait: assim o SIGTERM do PBS (estouro de walltime)
# é tratado na hora, e o cleanup (remover /tmp, parar o Ollama) realmente roda.
python main_eval.py "${ARGS[@]}" &
PY_PID=$!
trap 'echo "=== SIGTERM recebido (walltime?) ==="; kill $PY_PID 2>/dev/null; wait $PY_PID 2>/dev/null; exit 143' TERM INT
wait $PY_PID
RC=$?
trap - TERM INT

ELAPSED=$(( $(date +%s) - START_TS ))
if [ "$RC" -eq 0 ]; then
    echo "concluído em $(date)" > "$STOP_FILE"
    echo "=== BENCHMARK CONCLUÍDO: cadeia encerrada ($STOP_FILE) ==="
elif [ "$ELAPSED" -lt 600 ]; then
    parar "falha rápida (rc=$RC após ${ELAPSED}s): corrija e apague este arquivo para reiniciar"
else
    echo "=== python terminou com rc=$RC após ${ELAPSED}s; o próximo job da cadeia retoma ==="
    exit "$RC"
fi
