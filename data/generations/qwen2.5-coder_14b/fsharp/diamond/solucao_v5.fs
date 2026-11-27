module Diamond

let make letter =
    let alphabet = ['A'..'Z']
    let index = alphabet.IndexOf(letter)
    let size = 2 * index + 1
    let diamond = Array.create size ""

    let rec buildDiamond row =
        if row > index then
            let mirroredRow = size - row - 1
            diamond.[mirroredRow] <- diamond.[row]
        else
            let spaces = index - row
            let char = alphabet.[row]
            diamond.[row] <- String.replicate spaces " " + char.ToString() + String.replicate spaces " "
            if row > 0 then buildDiamond (row - 1)
            buildDiamond (row + 1)

    buildDiamond index
    diamond |> Array.toList

// Example usage:
// make 'C' |> List.iter (fun s -> printfn "%s" s)