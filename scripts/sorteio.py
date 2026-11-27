import urllib.request
import json
import random
from collections import defaultdict


SEMENTE_ALEATORIA = 112690
random.seed(SEMENTE_ALEATORIA)

QUANTIDADE_FACEIS = 10
QUANTIDADE_MEDIOS = 18

languages = ['python', 'java', 'csharp', 'elixir', 'clojure', 'fsharp']
exercicios_por_linguagem = {}
todos_os_detalhes = defaultdict(dict)

print("🛰️  Conectando ao repositório do Exercism...")

# 1. Coleta e processamento dos dados
for lang in languages:
    dados = None
    for branch in ['main', 'master']:
        url = f"https://raw.githubusercontent.com/exercism/{lang}/{branch}/config.json"
        try:
            req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
            with urllib.request.urlopen(req) as response:
                dados = json.loads(response.read().decode('utf-8'))
                break
        except Exception:
            continue
            
    if dados is None:
        print(f"❌ Erro crítico ao conectar com a track: {lang}")
        exit()

    exercises_dict = dados.get('exercises', {})
    lista_exercicios = exercises_dict.get('concept', []) + exercises_dict.get('practice', [])
    
    slugs_validos = set()
    for ex in lista_exercicios:
        if ex.get('status') == 'deprecated':
            continue
        slug = ex.get('slug')
        diff = ex.get('difficulty')
        if slug and diff is not None:
            slugs_validos.add(slug)
            todos_os_detalhes[slug][lang] = diff
            
    exercicios_por_linguagem[lang] = slugs_validos

# 2. Intersecção Universal
slugs_interseccao = set.intersection(*exercicios_por_linguagem.values())

banco_faceis = []
banco_medios = []
banco_dificeis = []

# 3. Classificação calibrada por faixas de dificuldade
for slug in slugs_interseccao:
    dificuldades = todos_os_detalhes[slug].values()
    media_diff = sum(dificuldades) / len(dificuldades)
    
    item = {'slug': slug, 'media': media_diff}
    
    if media_diff <= 4.5:
        banco_faceis.append(item)
    elif media_diff <= 8.0:
        banco_medios.append(item)
    else:
        banco_dificeis.append(item)

print("\n" + "="*60)
print("🎲 EXECUTANDO O SORTEIO DA AMOSTRA (N = 30)")
print("="*60)

# 4. Sorteio Aleatório Estratificado
sorteados_faceis = random.sample(banco_faceis, QUANTIDADE_FACEIS)
sorteados_medios = random.sample(banco_medios, QUANTIDADE_MEDIOS)
# Como só existem 2 difíceis no banco, pegamos os dois obrigatoriamente
sorteados_dificeis = banco_dificeis 

# Ordena cada bloco por dificuldade para exibição limpa
sorteados_faceis.sort(key=lambda x: x['media'])
sorteados_medios.sort(key=lambda x: x['media'])
sorteados_dificeis.sort(key=lambda x: x['media'])

# 5. Impressão do Relatório Final para a Metodologia
print(f"🟢 1. BLOCO FÁCIL (Sorteados {len(sorteados_faceis)} de {len(banco_faceis)} disponíveis):")
for i, ex in enumerate(sorteados_faceis, 1):
    print(f"   [{i:02d}] {ex['slug']:<25} (Média: {ex['media']:.2f})")

print(f"\n🟡 2. BLOCO MÉDIO (Sorteados {len(sorteados_medios)} de {len(banco_medios)} disponíveis):")
for i, ex in enumerate(sorteados_medios, 1):
    print(f"   [{i:02d}] {ex['slug']:<25} (Média: {ex['media']:.2f})")

print(f"\n🔴 3. BLOCO DIFÍCIL (Inclusão Total - {len(sorteados_dificeis)} de {len(banco_dificeis)} disponíveis):")
for i, ex in enumerate(sorteados_dificeis, 1):
    print(f"   [{i:02d}] {ex['slug']:<25} (Média: {ex['media']:.2f})")

print("\n" + "="*60)
print("📝 LISTA COMPACTA DOS SLUGS PARA O SEU PIPELINE:")
amostra_final_slugs = [ex['slug'] for ex in sorteados_faceis + sorteados_medios + sorteados_dificeis]
print(json.dumps(amostra_final_slugs))
print("="*60)