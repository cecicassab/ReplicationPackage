module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper current size sum exclude =
        match size, sum with
        | 1, s when not (Set.contains s exclude) -> [s]
        | 1, _ -> []
        | _, 0 -> []
        | _, _ when sum < 0 -> []
        | n, s ->
            [ for i in 1 .. 9 do
                if not (Set.contains i exclude) then
                    yield! helper (Set.add i current) (n - 1) (s - i) exclude ]
    List.sort (helper Set.empty size sum exclude)