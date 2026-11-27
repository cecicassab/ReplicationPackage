module KillerSudokuHelper

let combinations exclude size sum =
    let rec getCombinations exclude size sum =
        match size, sum with
        | 0, 0 -> [[]]
        | size, 0 -> []
        | 0, _ -> []
        | size, sum ->
            [ for digit in 1..9 do
                if not (List.contains digit exclude) then
                    for combination in getCombinations (digit::exclude) (size-1) (sum-digit) do
                        yield digit::combination ]
    getCombinations exclude size sum
    |> List.map (List.rev >> List.sort)
    |> List.sort