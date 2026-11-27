module ProteinTranslation

let proteins rna =
    let codons =
        [ ("AUG", "Methionine")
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
          ("UGA", "STOP") ]
        |> Map.ofList

    let rec proteinSeq =
        function
        | codon1 :: codon2 :: codon3 :: tail when codon1 + codon2 + codon3 = "UAA" ->
            "STOP" :: proteinSeq tail
        | codon1 :: codon2 :: codon3 :: tail when codon1 + codon2 + codon3 = "UAG" ->
            "STOP" :: proteinSeq tail
        | codon1 :: codon2 :: codon3 :: tail when codon1 + codon2 + codon3 = "UGA" ->
            "STOP" :: proteinSeq tail
        | codon1 :: codon2 :: codon3 :: tail ->
            let protein = codons.[codon1 + codon2 + codon3]
            protein :: proteinSeq tail
        | _ -> []

    proteinSeq rna