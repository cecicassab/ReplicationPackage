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
    let codons = 
        let len = rna.Length
        [for i in 0..3..(len - 1) do
            if i + 3 <= len then
                yield rna.Substring(i, 3)]
    let result = ResizeArray()
    for codon in codons do
        match codonMap.TryGetValue(codon) with
        | true, "STOP" -> 
            return result |> List.ofSeq
        | true, aa -> 
            result.Add(aa)
        | false -> 
            ()
    result |> List.ofSeq