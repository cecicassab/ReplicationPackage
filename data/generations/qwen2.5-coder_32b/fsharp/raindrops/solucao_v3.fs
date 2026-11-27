module Raindrops

let convert (number: int): string =
    let sounds =
        [ (3, "Pling")
          (5, "Plang")
          (7, "Plong") ]
        |> List.filter (fun (divisor, _) -> number % divisor = 0)
        |> List.map snd

    if List.isEmpty sounds then
        string number
    else
        String.concat "" sounds