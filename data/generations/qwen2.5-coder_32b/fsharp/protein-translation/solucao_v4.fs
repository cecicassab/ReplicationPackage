module ProteinTranslation

let proteins rna =
    let codonToAminoAcid =
        Map.ofList [
            ("AUG", "Methionine")
            ("UUU", "Phenylalanine"); ("UUC", "Phenylalanine")
            ("UUA", "Leucine"); ("UUG", "Leucine")
            ("UCU", "Serine"); ("UCC", "Serine"); ("UCA", "Serine"); ("UCG", "Serine")
            ("UAU", "Tyrosine"); ("UAC", "Tyrosine")
            ("UGU", "Cysteine"); ("UGC", "Cysteine")
            ("UGG", "Tryptophan")
            ("UAA", "STOP"); ("UAG", "STOP"); ("UGA", "STOP")
        ]

    let rec translateCodons codons =
        match codons with
        | [] -> []
        | codon::rest ->
            match Map.tryFind codon codonToAminoAcid with
            | Some "STOP" -> []
            | Some aminoAcid -> aminoAcid :: translateCodons rest
            | None -> translateCodons rest

    let rec chunk3 lst acc =
        match lst with
        | a::b::c::rest -> chunk3 rest ((a,b,c)::acc)
        | _ -> List.rev acc

    rna
    |> Seq.toList
    |> chunk3 []
    |> List.map (fun (a,b,c) -> sprintf "%c%c%c" a b c)
    |> translateCodons