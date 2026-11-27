module KillerSudokuHelper

let combinations exclude size sum =
    let rec findCombinations currentSum currentCombination remainingNumbers =
        if currentSum = sum && List.length currentCombination = size then
            [currentCombination]
        elif currentSum > sum || List.length currentCombination > size then
            []
        else
            List.collect (fun number ->
                if not (List.contains number exclude) && not (List.contains number currentCombination) then
                    findCombinations (currentSum + number) (number :: currentCombination) (List.except [number] remainingNumbers)
                else
                    []
            ) remainingNumbers

    findCombinations 0 [] [1..9]
    |> List.sort