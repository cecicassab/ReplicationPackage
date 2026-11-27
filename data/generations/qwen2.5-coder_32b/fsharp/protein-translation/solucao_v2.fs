module ProteinTranslation

let proteins rna =
    let codonToAminoAcid =
        Map.ofList [
            ("AUG", "Methionine")
            ("UUU", "Phenylalanine")
            ("UUC", "Phenylalanine")
            ("UUA", "Leucine")
            ("UUG", "Leucine")
            ("UCU", "Serine")
            ("UCC", "Serine")
            ("UCA", "Serine")
            ("UCG", "Serine")
            ("UAU", "Tyrosine")
            ("UAC", "Tyrosine")
            ("UGU", "Cysteine")
            ("UGC", "Cysteine")
            ("UGG", "Tryptophan")
            ("UAA", "STOP")
            ("UAG", "STOP")
            ("UGA", "STOP")
        ]

    let rec translateCodons codons =
        match codons with
        | [] -> []
        | codon::rest ->
            match Map.tryFind codon codonToAminoAcid with
            | Some "STOP" -> []
            | Some aminoAcid -> aminoAcid :: translateCodons rest
            | None -> translateCodons rest

    rna
    |> Seq.chunkBySize 3
    |> Seq.map (Seq.toArray >> System.String)
    |> Seq.toList
    |> translateCodons