module KillerSudokuHelper

let combinations exclude size sum =
    let digits = [1..9]
    let allCombinations = List.combinations digits size
    allCombinations
    |> List.filter (fun c -> 
        List.sum c = sum 
        && List.forall (fun x -> not (List.contains x exclude)) c)