module Poker

type Card = { suit: string; value: int }

let score (cards: Card list) =
    let groupBy (f: 'a -> 'b) (xs: 'a list) =
        xs
        |> List.map f
        |> List.countBy id
        |> List.map (fun (k, v) -> k, v)

    let suits = cards |> List.map (fun c -> c.suit)
    let values = cards |> List.map (fun c -> c.value)

    let suitGroups = groupBy id suits
    let valueGroups = groupBy id values

    let pairs =
        suitGroups
        |> List.filter (fun (k, v) -> v = 2)
        |> List.length

    let triplets =
        suitGroups
        |> List.filter (fun (k, v) -> v = 3)
        |> List.length

    let quads =
        suitGroups
        |> List.filter (fun (k, v) -> v = 4)
        |> List.length

    let flush =
        if suitGroups |> List.length = 1 then
            true
        else
            false

    let straight =
        let sorted = values |> List.sort
        let isStraight (xs: int list) =
            let rec loop (xs: int list) =
                match xs with
                | [] -> true
                | [ _ ] -> true
                | [ x; y ] -> x + 1 = y
                | x :: y :: ys -> x + 1 = y && loop (y :: ys)

            loop xs

        isStraight sorted

    let fullHouse =
        if pairs = 1 && triplets = 1 then
            true
        else
            false

    let twoPair =
        if pairs = 2 then
            true
        else
            false

    let onePair =
        if pairs = 1 then
            true
        else
            false

    let highCard =
        values
        |> List.max

    let score =
        if quads > 0 then
            8
        elif fullHouse then
            7
        elif flush && straight then
            6
        elif flush then
            5
        elif straight then
            4
        elif threeOfAKind then
            3
        elif twoPair then
            2
        elif onePair then
            1
        else
            0

    score