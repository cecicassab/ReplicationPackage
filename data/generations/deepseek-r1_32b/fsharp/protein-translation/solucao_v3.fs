module ProteinTranslation

let proteins rna = 
    let codonMap = 
        [ ("AUG", "Methionine");
          ("UUU", "Phenylalanine");
          ("UUC", "Phenylalanine");
          ("UUA", "Leucine");
          ("UUG", "Leucine");
          ("UCU", "Serine");
          ("UCC", "Serine");
          ("UCA", "Serine");
          ("UCG", "Serine");
          ("UAU", "Tyrosine");
          ("UAC", "Tyrosine");
          ("UGU", "Cysteine");
          ("UGC", "Cysteine");
          ("UGG", "Tryptophan");
          ("UAA", "STOP");
          ("UAG", "STOP");
          ("UGA", "STOP") ]
        |> dict

    let codons = 
        [for i in 0..3..(rna.Length - 3) do
            yield rna.Substring(i, 3)]

    let mutable result = System.Collections.Generic.List<string>()
    for codon in codons do
        match codonMap.TryGetValue(codon) with
        | (true, "STOP") -> break
        | (true, aa) -> result.Add(aa)
        | _ -> ()

    result |> List.ofSeq