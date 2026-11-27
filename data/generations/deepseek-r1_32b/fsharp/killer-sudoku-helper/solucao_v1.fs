module KillerSudokuHelper

let combinations exclude size sum =
    [1..9]
    |> Seq.combinations size
    |> Seq.filter (fun c -> 
        (c |> Seq.sum = sum) 
        && (c |> Seq.forall (fun d -> not (List.contains d exclude)))
    )
    |> Seq.map (fun c -> c |> List.ofSeq)
    |> List.ofSeq