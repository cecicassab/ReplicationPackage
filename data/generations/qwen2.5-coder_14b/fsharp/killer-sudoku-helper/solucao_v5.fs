module KillerSudokuHelper

let rec combinations exclude size sum =
    let digits = [1..9] |> List.except exclude
    let rec findCombinations currentSum currentCombination remainingDigits =
        if currentSum = sum && List.length currentCombination = size then
            [currentCombination]
        elif currentSum > sum || List.length currentCombination > size then
            []
        else
            match remainingDigits with
            | [] -> []
            | x::xs ->
                (findCombinations (currentSum + x) (currentCombination @ [x]) xs) @
                (findCombinations currentSum currentCombination xs)
    findCombinations 0 [] digits
    |> List.sort