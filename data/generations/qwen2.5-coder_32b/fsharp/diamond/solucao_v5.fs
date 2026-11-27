module Diamond

let make letter =
    let rec spaces n = if n = 0 then "" else " " + spaces (n - 1)
    let rec letters n c =
        if n = 0 then ""
        elif n = 1 then string c
        else string c + spaces (n - 2) + string c
    let rec buildDiamond acc n max =
        if n > max then acc
        else
            let line = spaces (max - n) + letters (2 * n - 1) (char (int 'A' + n - 1))
            buildDiamond (line :: acc) (n + 1) max
    let max = int letter - int 'A' + 1
    let top = buildDiamond [] 1 max
    let bottom = List.tail (List.rev top)
    List.append top bottom
    |> List.map (fun s -> s.Replace(" ", "·"))
    |> String.concat "\n"