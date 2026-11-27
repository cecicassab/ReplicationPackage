def proteins(strand):
    codon_to_amino = {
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
        if i + 3 > len(strand):
            break
        codon = strand[i:i+3]
        amino = codon_to_amino[codon]
        if amino == 'STOP':
            break
        protein.append(amino)
    return ''.join(protein)