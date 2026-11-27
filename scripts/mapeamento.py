import urllib.request
import json
from collections import defaultdict

# 1. Configurações iniciais
languages = ['python', 'java', 'csharp', 'elixir', 'clojure', 'fsharp']
exercicios_por_linguagem = {}
todos_os_detalhes = defaultdict(dict)

print("🔍 Iniciando varredura nos repositórios do Exercism...")
print("📥 Baixando e analisando os arquivos de configuração (isso pode levar alguns segundos)...\n")

# 2. Coleta de dados do GitHub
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
        print(f"❌ Falha ao obter dados para a linguagem: {lang}")
        continue

    # Extrai exercícios conceituais e de prática
    exercises_dict = dados.get('exercises', {})
    lista_exercicios = exercises_dict.get('concept', []) + exercises_dict.get('practice', [])
    
    slugs_validos = set()
    for ex in lista_exercicios:
        # Ignora os depreciados
        if ex.get('status') == 'deprecated':
            continue
            
        slug = ex.get('slug')
        diff = ex.get('difficulty')
        
        if slug and diff is not None:
            slugs_validos.add(slug)
            todos_os_detalhes[slug][lang] = diff
            
    exercicios_por_linguagem[lang] = slugs_validos
    print(f"✅ {lang.upper()}: {len(slugs_validos)} exercícios válidos mapeados.")

print("\n" + "="*50)
print("📊 PROCESSANDO INTERSECÇÃO UNIVERSAL")
print("="*50)

# 3. Cálculo da Intersecção (Slugs que existem em TODAS as 6 linguagens)
slugs_interseccao = set.intersection(*exercicios_por_linguagem.values())

fanceis_finais = []
medios_finais = []

# 4. Cálculo das médias de dificuldade e classificação
for slug in slugs_interseccao:
    dificuldades = todos_os_detalhes[slug].values()
    media_diff = sum(dificuldades) / len(dificuldades)
    
    info_exercicio = {
        'slug': slug,
        'media': media_diff,
        'detalhes': todos_os_detalhes[slug]
    }
    
    # Classificação baseada na nossa regra metodológica equilibrada
    if media_diff <= 4.5:
        fanceis_finais.append(info_exercicio)
    else:
        medios_finais.append(info_exercicio)

# Ordena os resultados por média de dificuldade para ficar bonito no relatório
fanceis_finais.sort(key=lambda x: x['media'])
medios_finais.sort(key=lambda x: x['media'])

# 5. Exibição dos Resultados Finais
print(f"\n🎯 Sucesso! Encontrados {len(slugs_interseccao)} exercícios idênticos em todas as 6 linguagens.\n")

print(f"🟢 CATEGORIA: FÁCEIS (Média de dificuldade <= 4.5) | Total: {len(fanceis_finais)}")
print("-" * 70)
for ex in fanceis_finais:
    print(f" - {ex['slug']:<25} | Média: {ex['media']:.2f}")

print(f"\n🟡 CATEGORIA: MÉDIOS (Média de dificuldade > 4.5) | Total: {len(medios_finais)}")
print("-" * 70)
for ex in medios_finais:
    print(f" - {ex['slug']:<25} | Média: {ex['media']:.2f}")

print("\n" + "="*50)
print("💡 DICA PARA O TCC:")
print(f"Você tem {len(fanceis_finais)} opções de Fáceis e {len(medios_finais)} de Médios.")
print("Agora você pode escolher os melhores ou usar um sorteio aleatório para o seu experimento.")
print("="*50)