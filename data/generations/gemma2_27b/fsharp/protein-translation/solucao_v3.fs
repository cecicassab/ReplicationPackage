module ProteinTranslation

let proteins rna =
    let codonMap =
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
    let rec translate rnaAcc =
        match rnaAcc with
        | "" -> []
        | _ when String.length rnaAcc < 3 -> []
        | codon ->
            let aminoAcid = codonMap |> List.tryFind (fun (k, _) -> k = codon)
            match aminoAcid with
            | Some(_, "STOP") -> []
            | Some(_, aa) -> aa :: translate (rnaAcc.Substring(3))
            | None -> translate (rnaAcc.Substring(1))
    translate rna