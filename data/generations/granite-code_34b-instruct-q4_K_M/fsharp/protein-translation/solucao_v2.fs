module ProteinTranslation

let proteins rna =
    let codonTable =
        [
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
        |> Map.ofList

    let codons =
        rna
        |> Seq.chunkBySize 3
        |> Seq.map (fun x -> String.concat "" x)
        |> Seq.toList

    let rec proteinSeq =
        match codons with
        | codon1 :: codon2 :: codon3 :: tail when codonTable.[codon1] = "STOP" ->
            [ codonTable.[codon1] ]
        | codon1 :: codon2 :: codon3 :: tail ->
            [ codonTable.[codon1] ] @ proteinSeq
        | _ -> []

    proteinSeq