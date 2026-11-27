module KillerSudokuHelper

let combinations exclude size sum =
    let rec generateCombinations acc remainingSum remainingSize =
        match remainingSize with
        | 0 -> [acc]
        | _ when remainingSum < 0 -> []
        | _ ->
            [ for i in 1 .. 9 do
                if not (List.contains i exclude) then
                    yield! generateCombinations (i :: acc) (remainingSum - i) (remainingSize - 1) ]

    generateCombinations [] sum size
    |> List.map List.rev