module Diamond

let make letter =
    let rec spaces n = if n <= 0 then "" else " " + spaces (n - 1)
    let rec chars n c = if n <= 0 then "" else c + chars (n - 1) c
    let rec range a b = if a > b then [] else a :: range (a + 1) b
    let letters = range 'A' letter
    let lines =
        letters
        |> List.collect (fun c ->
            let padding = spaces ((int letter - int c))
            let middle = if c = 'A' then "" else chars 1 c + spaces ((int c - int 'A') * 2 - 1) + chars 1 c
            [padding + chars 1 c + middle + padding])
    let top = lines
    let bottom = List.tail (List.rev top)
    top @ bottom
    |> String.concat "\n"