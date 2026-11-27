import urllib.request
import json

# Lista de linguagens divididas por paradigma conforme o escopo do seu TCC
languages = {
    'Orientado a Objetos': ['python', 'java', 'csharp'],
    'Funcional': ['elixir', 'clojure', 'fsharp']
}

def categorizar_dificuldade(num):
    # Mapeamento oficial do Exercism (Escala 1-10)
    if num <= 4:
        return 'Fácil'
    elif num <= 7:
        return 'Médio'
    else:
        return 'Difícil'

print("Iniciando mapeamento do catálogo do Exercism...\n")

for paradigma, lista_langs in languages.items():
    print(f"=========================================")
    print(f" PARADIGMA: {paradigma.upper()}")
    print(f"=========================================")
    
    for lang in lista_langs:
        dados = None
        # O script tenta a branch 'main', se falhar (404), tenta a antiga 'master'
        for branch in ['main', 'master']:
            url = f"https://raw.githubusercontent.com/exercism/{lang}/{branch}/config.json"
            try:
                # User-Agent adicionado para evitar bloqueios automáticos do GitHub
                req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
                with urllib.request.urlopen(req) as response:
                    dados = json.loads(response.read().decode('utf-8'))
                    break
            except Exception:
                continue
        
        if dados is None:
            print(f"❌ Não foi possível obter o arquivo config.json para: {lang}\n")
            continue
            
        exercises_dict = dados.get('exercises', {})
        # Mescla os exercícios de conceito (Iniciação) e de prática (Desafios)
        lista_exercicios = exercises_dict.get('concept', []) + exercises_dict.get('practice', [])
        
        totais = {'Fácil': 0, 'Médio': 0, 'Difícil': 0, 'Indefinido': 0}
        
        for ex in lista_exercicios:
            # Desconsidera exercícios marcados como depreciados/desativados
            if ex.get('status') == 'deprecated':
                continue
                
            diff = ex.get('difficulty')
            if diff is not None:
                label = categorizar_dificuldade(diff)
                totais[label] += 1
            else:
                totais['Indefinido'] += 1
                
        total_valido = totais['Fácil'] + totais['Médio'] + totais['Difícil']
        
        print(f"📈 Linguagem: {lang.upper()}")
        print(f"   - Total de Exercícios Ativos: {total_valido}")
        if total_valido > 0:
            pct_f = (totais['Fácil'] / total_valido) * 100
            pct_m = (totais['Médio'] / total_valido) * 100
            pct_d = (totais['Difícil'] / total_valido) * 100
            print(f"   - Fáceis   (1-4):  {totais['Fácil']} ({pct_f:.1f}%)")
            print(f"   - Médios   (5-7):  {totais['Médio']} ({pct_m:.1f}%)")
            print(f"   - Difíceis (8-10): {totais['Difícil']} ({pct_d:.1f}%)")
        else:
            print("   - Nenhum exercício mapeado.")
            
        if totais['Indefinido'] > 0:
            print(f"   - Sem dificuldade definida: {totais['Indefinido']}")
        print("-" * 41)