module Poker

type Suit = 
    | Hearts
    | Diamonds
    | Clubs
    | Spades

type Value = 
    | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten
    | Jack | Queen | King | Ace

type Card = { Value: Value; Suit: Suit }

type HandRank = 
    | HighCard of Value list
    | OnePair of Value * Value list
    | TwoPair of Value * Value * Value list
    | ThreeOfAKind of Value * Value list
    | Straight of Value
    | Flush of Value list
    | FullHouse of Value * Value
    | FourOfAKind of Value * Value list
    | StraightFlush of Value
    | RoyalFlush

let private cardValues = 
    [ Two; Three; Four; Five; Six; Seven; Eight; Nine; Ten; Jack; Queen; King; Ace ]

let private isStraight values =
    let sortedValues = List.sort values
    let rec checkConsecutive = function
        | [] | [_] -> true
        | x::y::xs -> (y = (match x with Ace -> Two | v -> Value (int v + 1))) && checkConsecutive (y::xs)
    checkConsecutive sortedValues

let private isFlush (hand: Card list) =
    let suits = List.map (fun card -> card.Suit) hand
    List.length (List.distinct suits) = 1

let private valueCounts (hand: Card list) =
    hand 
    |> List.groupBy (fun card -> card.Value)
    |> List.map (fun (value, cards) -> (value, List.length cards))
    |> List.sortByDescending snd

let private evaluateHand (hand: Card list) =
    let values = List.map (fun card -> card.Value) hand
    let counts = valueCounts hand
    match counts with
    | (v1, 4)::xs -> FourOfAKind (v1, List.map fst xs)
    | (v1, 3)::(v2, 2)::xs -> FullHouse (v1, v2)
    | (v1, 3)::xs -> ThreeOfAKind (v1, List.map fst xs)
    | (v1, 2)::(v2, 2)::xs -> TwoPair (v1, v2, List.map fst xs)
    | (v1, 2)::xs -> OnePair (v1, List.map fst xs)
    | _ -> 
        if isFlush hand then
            if isStraight values then
                if List.contains Ace values && List.contains Ten values then
                    RoyalFlush
                else
                    StraightFlush (List.max values)
            elif isStraight values then
                Straight (List.max values)
            else
                Flush (List.sortDescending values)
        else
            HighCard (List.sortDescending values)

let bestHands (hands: Card list list) =
    let rankedHands = List.map (fun hand -> (evaluateHand hand, hand)) hands
    let bestRank = List.max (List.map fst rankedHands)
    List.map snd (List.filter (fun (rank, _) -> rank = bestRank) rankedHands)