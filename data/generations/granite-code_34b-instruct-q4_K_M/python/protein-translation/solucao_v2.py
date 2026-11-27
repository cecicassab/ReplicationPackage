def proteins(strand):
    codon_table = {
        "AUG": "Methionine",
        "UUU": "Phenylalanine",
        "UUC": "Phenylalanine",
        "UUA": "Leucine",
        "UUG": "Leucine",
        "UCU": "Serine",
        "UCC": "Serine",
        "UCA": "Serine",
        "UCG": "Serine",
        "UAU": "Tyrosine",
        "UAC": "Tyrosine",
        "UGU": "Cysteine",
        "UGC": "Cysteine",
        "UGG": "Tryptophan",
        "UAA": "STOP",
        "UAG": "STOP",
        "UGA": "STOP",
    }

    amino_acids = []
    i = 0
    while i < len(strand):
        codon = strand[i:i+3]
        if codon in codon_table:
            amino_acid = codon_table[codon]
            if amino_acid == "STOP":
                break
            amino_acids.append(amino_acid)
            i += 3
        else:
            raise ValueError(f"Invalid codon: {codon}")

    return amino_acids