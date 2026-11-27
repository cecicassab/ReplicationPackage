module Diamond

let make letter =
    let rec spaces n = if n = 0 then "" else " " + spaces (n - 1)
    let rec chars n c = if n = 0 then "" else c + chars (n - 1) c
    let rec buildDiamond acc n max =
        if n > max then acc
        else
            let leadingSpaces = spaces (max - n)
            let innerSpaces = if n = 0 then "" else spaces ((n - 1) * 2 + 1)
            let line = leadingSpaces + (char (int 'A' + n)) + innerSpaces + (if n = 0 then "" else (char (int 'A' + n)) |> string) + leadingSpaces
            buildDiamond (line :: acc) (n + 1) max
    let maxIndex = int letter - int 'A'
    let topHalf = buildDiamond [] 0 maxIndex
    let bottomHalf = List.rev (List.tail topHalf)
    (topHalf @ bottomHalf) |> List.map (fun s -> s.Replace(" ", "·")) |> String.concat "\n"