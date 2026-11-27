module Poker

type Suit = 
    | Hearts
    | Diamonds
    | Clubs
    | Spades

type Value = 
    | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten
    | Jack | Queen | King | Ace

type Card = 
    { Value: Value; Suit: Suit }

type Hand = 
    | HighCard of Value list
    | OnePair of Value * Value list
    | TwoPair of Value * Value * Value list
    | ThreeOfAKind of Value * Value list
    | Straight of Value list
    | Flush of Suit * Value list
    | FullHouse of Value * Value
    | FourOfAKind of Value * Value list
    | StraightFlush of Suit * Value list
    | RoyalFlush of Suit

let cardValueOrder = 
    [ Two; Three; Four; Five; Six; Seven; Eight; Nine; Ten; Jack; Queen; King; Ace ]

let isStraight values =
    let sortedValues = List.sortBy (fun v -> List.findIndex ((=) v) cardValueOrder) values
    let rec checkStraight = function
        | [] | [_] | [_; _] -> true
        | x::y::xs -> (List.findIndex ((=) y) cardValueOrder - List.findIndex ((=) x) cardValueOrder = 1) && checkStraight (y::xs)
    checkStraight sortedValues

let evaluateHand (cards: Card list) : Hand =
    let groupedByValue = cards |> List.groupBy (fun c -> c.Value) |> List.sortByDescending (fun (v, cs) -> List.length cs, List.findIndex ((=) v) cardValueOrder)
    let values = groupedByValue |> List.map (fun (v, _) -> v)
    let suits = cards |> List.groupBy (fun c -> c.Suit)
    let isFlush = suits.Length = 1
    let isStraightHand = isStraight values

    match groupedByValue with
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }; { Value = v5; _ }] when isStraightHand && isFlush && v5 = Ace -> RoyalFlush (List.head suits).Key
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }; { Value = v5; _ }] when isStraightHand && isFlush -> StraightFlush (List.head suits).Key, values
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }; { Value = v5; _ }] when isFlush -> Flush ((List.head suits).Key, values)
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }; { Value = v5; _ }] when isStraightHand -> Straight values
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }] -> FourOfAKind (v1, List.tail values)
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }] when List.length (List.head groupedByValue).Item2 = 3 -> FullHouse (v1, v2)
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }] -> ThreeOfAKind (v1, List.tail values)
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }] when List.length (List.head groupedByValue).Item2 = 2 && List.length (List.nth groupedByValue 1).Item2 = 2 -> TwoPair (v1, v2, List.tail (List.tail values))
    | [{ Value = v1; _ }; { Value = v2; _ }; { Value = v3; _ }; { Value = v4; _ }] when List.length (List.head groupedByValue).Item2 = 2 -> OnePair (v1, List.tail values)
    | _ -> HighCard values

let bestHands (hands: Card list list) : Card list list =
    let evaluatedHands = hands |> List.map (fun h -> (evaluateHand h, h))
    let bestHand = evaluatedHands |> List.maxBy (fun (h, _) -> h)
    evaluatedHands |> List.filter (fun (h, _) -> h = bestHand) |> List.map snd