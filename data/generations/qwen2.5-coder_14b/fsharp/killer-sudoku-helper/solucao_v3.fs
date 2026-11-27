module KillerSudokuHelper

let combinations exclude size sum =
    let rec findCombinations currentSum currentCombination remainingNumbers =
        if currentSum = sum && List.length currentCombination = size then
            [List.rev currentCombination]
        elif currentSum > sum || List.length currentCombination > size then
            []
        else
            List.collect (fun number ->
                if List.contains number exclude || List.contains number currentCombination then
                    []
                else
                    findCombinations (currentSum + number) (number :: currentCombination) remainingNumbers
            ) remainingNumbers

    let allNumbers = [1..9]
    let validNumbers = List.filter (fun n -> not (List.contains n exclude)) allNumbers
    findCombinations 0 [] validNumbers
    |> List.sort