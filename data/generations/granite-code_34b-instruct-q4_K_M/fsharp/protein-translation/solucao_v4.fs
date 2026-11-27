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
        | codon1 :: codon2 :: codon3 :: tail when codons.ContainsKey(codon1 + codon2 + codon3) ->
            codons.[codon1 + codon2 + codon3] :: proteinSeq tail
        | codon1 :: codon2 :: codon3 :: tail when codons.ContainsKey(codon1 + codon2) ->
            codons.[codon1 + codon2] :: proteinSeq tail
        | _ -> []

    proteinSeq rna
    |> List.takeWhile ((<>) "STOP")