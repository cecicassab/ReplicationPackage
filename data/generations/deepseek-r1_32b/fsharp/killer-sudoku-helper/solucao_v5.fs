module KillerSudokuHelper

let combinations exclude size sum =
    let rec generateCombinations current start remainingSum remainingSize =
        if remainingSize = 0 then
            if remainingSum = 0 then [current]
            else []
        else
            let minNumber = if current.IsEmpty then 1 else current.Last + 1
            let maxNumber = min 9 remainingSum
            let mutable result = []
            for i in minNumber .. maxNumber do
                if i > remainingSum then continue
                let newSum = remainingSum - i
                let newSize = remainingSize - 1
                let newCurrent = current @ [i]
                let subCombinations = generateCombinations newCurrent (i + 1) newSum newSize
                result <- result @ subCombinations
            result
    let allCombinations = generateCombinations [] 1 sum size
    allCombinations
    |> List.filter (fun comb -> 
        comb |> List.forall (fun d -> not (List.contains d exclude)))