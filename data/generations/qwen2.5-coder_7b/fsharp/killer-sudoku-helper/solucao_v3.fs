module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper current size sum exclude =
        match size, sum with
        | 1, s when not (List.contains s exclude) -> [s]
        | 1, _ -> []
        | _, 0 -> []
        | _, _ when sum < 0 -> []
        | n, s ->
            [ for i in 1 .. 9 do
                if not (List.contains i exclude) then
                    yield! helper (i :: current) (n - 1) (s - i) exclude ]
    List.sort (helper [] size sum exclude)