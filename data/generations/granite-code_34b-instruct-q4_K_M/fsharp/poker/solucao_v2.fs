module Poker

type Card = {suit:string; value:int}

let bestHands (hands: Card list list) =
    hands
    |> List.map (fun hand -> 
        let suit = hand |> List.head |> fun x -> x.suit
        let values = hand |> List.map (fun x -> x.value)
        let flush = values |> List.forall (fun x -> x = values |> List.head)
        let straight = values |> List.sort = values
        let threeOfAKind = values |> List.countBy id |> List.exists (fun x -> fst x = 3)
        let twoPair = values |> List.countBy id |> List.exists (fun x -> fst x = 2)
        let pair = values |> List.countBy id |> List.exists (fun x -> fst x = 2)
        let highCard = values |> List.max
        (flush, straight, threeOfAKind, twoPair, pair, highCard))
    |> List.maxBy (fun x -> x)