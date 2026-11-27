module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper current size sum exclude =
        match size, sum with
        | 1, s when s > 0 && s <= 9 && not (List.contains s exclude) -> [s]
        | 1, _ -> []
        | _, s when s <= 0 -> []
        | n, s ->
            [ for i in 1 .. 9 when not (List.contains i exclude) ->
                let remainingSum = s - i
                let remainingSize = n - 1
                for combo in helper (i :: exclude) remainingSize remainingSum exclude ->
                    i :: combo ]
    List.sort (helper [] size sum exclude)