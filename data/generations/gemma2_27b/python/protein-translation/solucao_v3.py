def proteins(strand):
    codon_table = {
        "AUG": "Methionine",
        "UUU": "Phenylalanine", "UUC": "Phenylalanine",
        "UUA": "Leucine", "UUG": "Leucine",
        "UCU": "Serine", "UCC": "Serine", "UCA": "Serine", "UCG": "Serine",
        "UAU": "Tyrosine", "UAC": "Tyrosine",
        "UGU": "Cysteine", "UGC": "Cysteine",
        "UGG": "Tryptophan",
        "UAA": "STOP", "UAG": "STOP", "UGA": "STOP"
    }
    protein_sequence = []
    for i in range(0, len(strand), 3):
        codon = strand[i:i+3]
        if codon_table.get(codon) == "STOP":
            break
        protein_sequence.append(codon_table.get(codon))
    return protein_sequence