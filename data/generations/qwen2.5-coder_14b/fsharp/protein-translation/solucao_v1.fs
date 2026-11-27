module ProteinTranslation

let proteins rna =
    let codonToAminoAcid = function
        | "AUG" -> Some "Methionine"
        | "UUU" | "UUC" -> Some "Phenylalanine"
        | "UUA" | "UUG" -> Some "Leucine"
        | "UCU" | "UCC" | "UCA" | "UCG" -> Some "Serine"
        | "UAU" | "UAC" -> Some "Tyrosine"
        | "UGU" | "UGC" -> Some "Cysteine"
        | "UGG" -> Some "Tryptophan"
        | "UAA" | "UAG" | "UGA" -> None
        | _ -> failwith "Invalid codon"

    let rec translateCodons = function
        | [] -> []
        | codon :: rest ->
            match codonToAminoAcid codon with
            | Some aminoAcid -> aminoAcid :: translateCodons rest
            | None -> []

    rna
    |> Seq.chunkBySize 3
    |> Seq.map (System.String.Concat)
    |> Seq.toList
    |> translateCodons