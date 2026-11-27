module KillerSudokuHelper

let combinations exclude size sum =
    let rec getCombinations exclude size sum =
        match size, sum with
        | 0, 0 -> [[]]
        | s, s when s > 9 -> []
        | s, s when s < 1 -> []
        | s, s when s = 1 -> [[1]]
        | s, s ->
            [ for i in 1..9 do
                if not (List.contains i exclude) then
                    for c in getCombinations (i::exclude) (s-i) (sum-i) do
                        yield i::c ]
    getCombinations exclude size sum
    |> List.map (List.sort)