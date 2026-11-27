def proteins(strand):
    codons = {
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

    protein = ""
    i = 0
    while i < len(strand):
        codon = strand[i:i+3]
        if codon in codons:
            if codons[codon] == "STOP":
                break
            else:
                protein += codons[codon]
                i += 3
        else:
            raise ValueError("Invalid codon: " + codon)

    return protein