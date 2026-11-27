let proteins rna =
    let codonMap =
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
    rna
    |> Seq.chunkBySize 3
    |> Seq.takeWhile (fun codon -> codon |> Seq.forall (fun c -> Char.IsUpper c))
    |> Seq.map (fun codon -> codon |> String.concat "")
    |> Seq.map (fun codon -> codonMap |> Seq.find (fun (k, _) -> k = codon) |> snd)
    |> Seq.takeWhile (fun aa -> aa <> "STOP")
    |> String.concat " "