module ProteinTranslation

let proteins rna = 
    let codonMap = 
        [
            ("AUG", "Methionine");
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
            ("UGA", "STOP");
        ]
        |> dict
    let mutable result = []
    let mutable i = 0
    while i <= rna.Length - 3 do
        let codon = rna.Substring(i, 3)
        match codonMap.TryGetValue(codon) with
        | (true, "STOP") -> 
            break
        | (true, aa) -> 
            result <- aa :: result
        | _ -> 
            ()
        i += 3
    result |> List.rev |> String.concat ""