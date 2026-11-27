module Diamond

let make letter =
    let alphabet = [ 'A' .. 'Z' ]
    let rec makeDiamond' current max =
        match current with
        | current when current = max -> [ string current ]
        | current when current > max -> []
        | _ ->
            let top =
                alphabet
                |> List.skipWhile (fun x -> x < current)
                |> List.takeWhile (fun x -> x <= max)
                |> List.map string
            let bottom =
                alphabet
                |> List.skipWhile (fun x -> x <= current)
                |> List.takeWhile (fun x -> x <= max)
                |> List.map string
            let topPadded =
                top
                |> List.map (fun x -> x.PadLeft(max - current + 1 + x.Length))
            let bottomPadded =
                bottom
                |> List.map (fun x -> x.PadRight(max - current + 1 + x.Length))
            let diamond = topPadded @ bottomPadded
            diamond @ makeDiamond' (current + 1) max

    let max = int letter - 64
    makeDiamond' 'A' max