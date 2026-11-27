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
        let numCodons = len / 3
        [0..numCodons-1]
        |> List.map (fun i -> rna.Substring(i*3, 3))
    let mutable result = []
    for codon in codons do
        let amino = codonMap.[codon]
        if amino = "STOP" then
            break
        else
            result <- amino :: result
    List.rev result