module Series

let slices (str:string) length =
    let rec slices' (str:string) length index acc =
        if length > str.Length then acc
        elif length = str.Length then str::acc
        else
            let sub = str.Substring(index, length)
            slices' str length (index + 1) (sub::acc)
    slices' str length 0 []
    |> List.rev