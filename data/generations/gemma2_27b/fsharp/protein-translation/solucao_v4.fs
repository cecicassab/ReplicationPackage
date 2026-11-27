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
        | codon when codonMap |> List.exists (fun (k, _) -> k = codon) ->
            let aminoAcid = codonMap |> List.find (fun (k, v) -> k = codon) |> snd
            if aminoAcid = "STOP" then
                []
            else
                aminoAcid :: translate (rnaAcc.Substring(3))
        | _ -> []
    translate rna