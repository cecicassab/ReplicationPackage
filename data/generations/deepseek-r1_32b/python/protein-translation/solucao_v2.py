def proteins(strand):
    codon_map = {
        'AUG': 'Methionine',
        'UUU': 'Phenylalanine',
        'UUC': 'Phenylalanine',
        'UUA': 'Leucine',
        'UUG': 'Leucine',
        'UCU': 'Serine',
        'UCC': 'Serine',
        'UCA': 'Serine',
        'UCG': 'Serine',
        'UAU': 'Tyrosine',
        'UAC': 'Tyrosine',
        'UGU': 'Cysteine',
        'UGC': 'Cysteine',
        'UGG': 'Tryptophan',
        'UAA': 'STOP',
        'UAG': 'STOP',
        'UGA': 'STOP'
    }
    
    protein = []
    for i in range(0, len(strand), 3):
        codon = strand[i:i+3]
        if len(codon) < 3:
            break
        amino = codon_map.get(codon, None)
        if amino == 'STOP':
            break
        if amino is not None:
            protein.append(amino)
    return ''.join(protein)