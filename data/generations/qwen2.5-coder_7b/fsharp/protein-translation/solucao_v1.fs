module ProteinTranslation

let proteins rna =
    let codonToAminoAcid = 
        dict [
            ("AUG", "Methionine")
            ("UUU", "Phenylalanine"); ("UUC", "Phenylalanine")
            ("UUA", "Leucine"); ("UUG", "Leucine")
            ("UCU", "Serine"); ("UCC", "Serine"); ("UCA", "Serine"); ("UCG", "Serine")
            ("UAU", "Tyrosine"); ("UAC", "Tyrosine")
            ("UGU", "Cysteine"); ("UGC", "Cysteine")
            ("UGG", "Tryptophan")
            ("UAA", "STOP"); ("UAG", "STOP"); ("UGA", "STOP")
        ]

    let rec translate rna =
        match rna with
        | [] -> []
        | codon :: rest ->
            match codonToAminoAcid.[codon] with
            | "STOP" -> []
            | aa -> aa :: translate rest

    translate (List.ofSeq rna)