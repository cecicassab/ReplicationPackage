module ProteinTranslation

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

let proteins rna =
    let rec translate codons acc =
        match codons with
        | [] -> List.rev acc
        | codon :: rest ->
            match codonToAminoAcid codon with
            | Some aminoAcid -> translate rest (aminoAcid :: acc)
            | None -> List.rev acc
    translate (List.chunkBySize 3 (Seq.toList rna)) []