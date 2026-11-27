# LLM code generation: object-oriented vs. functional languages

Replication package for the paper **"Comparative Evaluation of LLMs Code Quality on Object-Oriented and Functional Paradigms"** (Cassab and Vegi, 2026). <!-- TODO: link to the paper / DOI -->

We asked local, open-weight LLMs to solve 30 [Exercism](https://exercism.org) exercises in three object-oriented languages (Python, Java, C#) and three functional languages (Elixir, F#, Clojure). Each solution was run against the track's official test suite. This repository contains the evaluation pipeline and the analysis scripts. It also contains every generated sample: the code that was tested and the model's full response.

## Contents

```
scripts/                     pipeline and analysis code (comments in Portuguese)
  sorteio.py                 stratified random selection of the exercises
  mapeamento.py, contagem.py exploration of the Exercism catalogue (not needed to reproduce)
  main_eval.py               generation + testing + BLEU (Ollama via LiteLLM)
  submeter_tcc.sh            PBS job script that starts Ollama and runs main_eval.py
  encadear.sh                submits a chain of dependent PBS jobs that resume each other
  retestar_timeouts.py       re-runs the tests of samples that timed out (same code, longer limit)
  submeter_reteste.sh        PBS job script for retestar_timeouts.py
  analisar_resultados.py     deduplication, outcome classification, tables and statistical tests
  tabelas_principais.sh      runs the analysis for the main model set (RQ1, RQ2, RQ3, RQ5)
  tabelas_sem_70b.sh         runs the analysis for all models in the package, including RQ4
data/
  selected_exercises.txt     the 30 exercises, by difficulty block
  results/                   raw per-sample results, one CSV per model and language group
  analysis/                  deduplicated samples with an outcome category (analysis input)
  generations/               generated code and full responses, one folder per model
    manifest.csv             one row per sample, linking results to files
  coverage.csv               complete exercises and valid samples per model and language
tables/                      tables produced by analisar_resultados.py (.csv and .tex)
environment/
  exercism_commits.csv       commit of each Exercism track used
  models.csv                 Ollama tag, digest, parameter count and quantization of each model
  versions.txt               versions of Ollama, Python, .NET, Java, Leiningen, Elixir
  pip_freeze.txt             full Python environment
requirements.txt             Python packages used by main_eval.py
```

## Experimental setup

| | |
|---|---|
| Models | `deepseek-r1:32b`, `qwen2.5-coder:32b`, `gemma2:27b`, `granite-code:34b-instruct-q4_K_M` (main set); `qwen2.5-coder:7b` and `qwen2.5-coder:14b`, compared with `qwen2.5-coder:32b` (model size, RQ4). Digests and quantization are in `environment/models.csv`. A run of `deepseek-r1:70b` was started but could not be completed in time on CPU, so it is not part of the study or of this package |
| Inference | Ollama on CPU, called through LiteLLM; temperature 0.2; `max_tokens` = `num_ctx` = 8192 |
| Samples | 5 per model, language and exercise (pass@1 and pass@5) |
| Languages | OO: Python, Java, C#. FP: Elixir, F#, Clojure |
| Exercises | 30 practice exercises present in all six tracks: 10 Easy, 18 Medium, 2 Hard |
| Metrics | pass@5 (at least one of the 5 samples passes all tests), pass@1 (fraction of samples that pass), BLEU against the track's exemplar solution |

**Exercise selection.** `sorteio.py` takes the non-deprecated exercises that exist in all six tracks. It averages each exercise's difficulty across the tracks and puts it in a block: Easy (≤ 4.5), Medium (≤ 8.0) or Hard (> 8.0). It then draws 10 of 61 Easy and 18 of 25 Medium exercises with seed 112690, and keeps both Hard ones. Re-running it does not necessarily give the same list: the catalogue changes over time, and the script iterates over a Python `set`, whose order depends on hash randomization. **The authoritative list is `data/selected_exercises.txt`** (also `AMOSTRA_SLUGS` in `main_eval.py`).

**Prompt.** The prompt is built from the exercise's `.docs/instructions.md` and the starter code (stub), and asks for code only. The template is in `build_prompt()` in `main_eval.py`. The code block is extracted from the response, with DeepSeek-R1's `<think>` reasoning removed. It is written to the file the tests import, and the track's test command runs in an isolated copy of the exercise. The exemplar solution (`.meta`) is removed from that copy.

## Data

### Per-sample results (`data/results/resultados_<model>_<languages>_amostras.csv`)

One row per generation. Rows are appended as samples finish, so a sample can appear more than once (see *Duplicates and retries*).

| Column | Meaning |
|---|---|
| `Linguagem` | Exercism track (`python`, `java`, `csharp`, `elixir`, `fsharp`, `clojure`) |
| `Exercicio` | exercise slug |
| `Modelo`, `Temperatura` | model (`ollama/<tag>`) and sampling temperature |
| `Amostra` | sample index, 1–5 |
| `Passou` | `True` if all tests passed |
| `Returncode` | `0` passed; `> 0` exit code of the test runner (failure); `-1` test timeout; `-2` generation/infrastructure error; `-3` test toolchain failed to start; `-4` no code in the response; `-5` generation aborted by Ollama's repeat limit (model loop) |
| `Tempo_Geracao_s`, `Tempo_Teste_s` | generation and test time, in seconds |
| `Finish_Reason` | as reported by LiteLLM. Ollama reports `stop` even for truncated generations, so use the token counts instead |
| `BLEU` | sentence BLEU (NLTK, smoothing method 1, tokens `\w+` and punctuation) against the exemplar; empty when there was no code |
| `Erro` | first lines of the error output, up to 200 characters (some messages are in Portuguese) |
| `Tokens_Prompt`, `Tokens_Gerados` | prompt and generated tokens; empty in rows written before token counting was added |

`resultados_<model>_<languages>.csv` is the per-exercise summary written alongside it (`Acertos_em_5` = samples passed, `Pass@5`, mean BLEU).

### Re-tested timeouts (`data/results/retestes.csv`)

Some test runs exceeded the time limit because the cluster node was overloaded, not because of the generated code. Every sample whose tests timed out (`Returncode` `-1`) was therefore run again by `retestar_timeouts.py`. The re-run used the same saved code (no new generation), the same procedure, a longer limit (`Timeout_Reteste_s`) and a node that was not overloaded. The raw CSVs are left unchanged. `analisar_resultados.py --retestes` replaces the test outcome of those samples with the re-test result, and marks them with `Retestado = True` in the analysis files.

### Analysis input (`data/analysis/amostras_dedup*.csv`)

These are the per-sample results after deduplication, with an extra `Categoria` column: `passou` (passed), `falha_teste` (test failure), `erro_compilacao` (compilation or syntax error), `timeout_teste`, `truncado` (generation reached the token limit), `texto_sem_codigo` (no code block), `resposta_vazia` (empty response), `loop`. `amostras_dedup_principais.csv` holds the four main models.

### Generations (`data/generations/<model>/<language>/<exercise>/`)

- `solucao_vN.<ext>`: the code extracted from sample *N* and run against the tests.
- `solucao_vN.raw.txt`: the model's full response. For DeepSeek-R1 it includes the reasoning (`<think>...</think>`), which shows whether a truncated sample was still reasoning or stuck in a loop.

`manifest.csv` has one row per sample: model, language, exercise, sample, outcome (`Passed`, `Returncode`, `BLEU`, `Finish_Reason`, `Tokens_Generated`), `Row_Status` and the paths of the two files. A path is empty when the generation failed before any output was saved (`Returncode` `-2` or `-5`).

### Duplicates and retries

- Rows with `Returncode` `-2` or `-3` are infrastructure failures, not model failures. The pipeline retries them, and the analysis ignores them. The exception is older `-2` rows whose error is Ollama's repeat limit: those count as model loops.
- A few samples were generated twice, when two jobs processed the same exercise in parallel. The analysis keeps the **first** valid row of each sample. Each sample's code file is overwritten by the **last** generation, though. `Row_Status` flags these cases:
  - `ok`: one valid row;
  - `duplicate_consistent`: several valid rows with the same outcome and BLEU;
  - `duplicate_inconsistent`: several rows with different outcomes, so the file may not be the generation counted in the analysis;
  - `infra_only`: no valid row.

## Reproducing

**Analysis only** (Python ≥ 3.8, standard library):

```bash
cd scripts
RESULTADOS_DIR=../data/results ./tabelas_principais.sh --pass1   # main set: RQ1, RQ2, RQ3, RQ5
RESULTADOS_DIR=../data/results ./tabelas_sem_70b.sh --pass1      # all models, including RQ4
```

Both scripts apply `data/results/retestes.csv`.

**Generation.** Running the generation requires:

- Ollama with the models in `environment/models.csv`;
- the toolchains in `environment/versions.txt`: Python + pytest, .NET SDK, JDK (Gradle wrapper of each exercise), Leiningen and Elixir/Mix;
- the six tracks cloned at the commits in `environment/exercism_commits.csv`:

```bash
for t in python java csharp elixir fsharp clojure; do
  git clone https://github.com/exercism/$t ~/repos_exercism/$t
  git -C ~/repos_exercism/$t checkout <commit from exercism_commits.csv>
done
pip install -r requirements.txt
ollama serve &
python scripts/main_eval.py qwen2.5-coder:32b --output resultados_qwen.csv --languages python fsharp
```

`main_eval.py` resumes from its output CSV, so it can be stopped and restarted. On a PBS cluster, use `encadear.sh` (see the header of `submeter_tcc.sh` for the variables). CPU inference is slow: a 32B model needed days per language. Even at a fixed temperature, results can vary across Ollama versions and hardware.

## License

- Code (`scripts/`): MIT, see `LICENSE`.
- Data (`data/`, `tables/`): CC BY 4.0, see `LICENSE-DATA.md`. Use of the generated outputs may also be subject to the terms of the models that produced them.
- Exercise instructions, starter code and tests belong to the Exercism tracks and are not redistributed here. Each track has its own license.

## Citation

See `CITATION.cff`. <!-- TODO: BibTeX entry of the paper -->
