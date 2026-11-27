module Poker

type Card = { suit: string; value: string }

let score (hand: Card list) =
    hand
    |> List.countBy (fun c -> c.value)
    |> List.sortByDescending (fun (_, count) -> count)
    |> List.map fst
    |> List.tryHead
    |> function
        | Some value ->
            if value = "flush" then
                "flush"
            else
                "high card"
        | None -> "invalid"