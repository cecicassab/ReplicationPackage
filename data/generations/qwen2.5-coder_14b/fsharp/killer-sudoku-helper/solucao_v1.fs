module KillerSudokuHelper

let combinations exclude size sum =
    let rec findCombinations currentSum currentCombination remainingNumbers =
        if currentSum = sum then
            [List.rev currentCombination]
        elif currentSum > sum || List.isEmpty remainingNumbers then
            []
        else
            let head = List.head remainingNumbers
            let tail = List.tail remainingNumbers
            let withHead = findCombinations (currentSum + head) (head :: currentCombination) tail
            let withoutHead = findCombinations currentSum currentCombination tail
            withHead @ withoutHead

    let allNumbers = [1..9]
    let validNumbers = List.except exclude allNumbers
    findCombinations 0 [] validNumbers
    |> List.filter (fun comb -> List.length comb = size)
    |> List.sort