module Poker

type Suit = 
    | Hearts
    | Diamonds
    | Clubs
    | Spades

type Value = 
    | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten
    | Jack | Queen | King | Ace

type Card = {
    Value: Value
    Suit: Suit
}

type Hand = Card list

type HandRank = 
    | HighCard of Value list
    | OnePair of Value * Value list
    | TwoPair of Value * Value * Value list
    | ThreeOfAKind of Value * Value list
    | Straight of Value list
    | Flush of Value list
    | FullHouse of Value * Value
    | FourOfAKind of Value * Value list
    | StraightFlush of Value list
    | RoyalFlush

let private compareHands (hand1: HandRank) (hand2: HandRank) =
    let compareValues (vs1: Value list) (vs2: Value list) =
        List.zip vs1 vs2
        |> List.tryFind (fun (v1, v2) -> v1 <> v2)
        |> Option.map (fun (v1, v2) -> compare v1 v2)
        |> Option.defaultValue 0
    match hand1, hand2 with
    | RoyalFlush, RoyalFlush -> 0
    | RoyalFlush, _ -> 1
    | _, RoyalFlush -> -1
    | StraightFlush vs1, StraightFlush vs2 -> compareValues vs1 vs2
    | StraightFlush _, _ -> 1
    | _, StraightFlush _ -> -1
    | FourOfAKind (v1, vs1), FourOfAKind (v2, vs2) -> 
        match compare v1 v2 with
        | 0 -> compareValues vs1 vs2
        | x -> x
    | FourOfAKind _, _ -> 1
    | _, FourOfAKind _ -> -1
    | FullHouse (v1, v2), FullHouse (v3, v4) -> 
        match compare v1 v3 with
        | 0 -> compare v2 v4
        | x -> x
    | FullHouse _, _ -> 1
    | _, FullHouse _ -> -1
    | Flush vs1, Flush vs2 -> compareValues vs1 vs2
    | Flush _, _ -> 1
    | _, Flush _ -> -1
    | Straight vs1, Straight vs2 -> compareValues vs1 vs2
    | Straight _, _ -> 1
    | _, Straight _ -> -1
    | ThreeOfAKind (v1, vs1), ThreeOfAKind (v2, vs2) -> 
        match compare v1 v2 with
        | 0 -> compareValues vs1 vs2
        | x -> x
    | ThreeOfAKind _, _ -> 1
    | _, ThreeOfAKind _ -> -1
    | TwoPair (v1, v2, vs1), TwoPair (v3, v4, vs2) -> 
        match compare v1 v3 with
        | 0 -> match compare v2 v4 with
               | 0 -> compareValues vs1 vs2
               | x -> x
        | x -> x
    | TwoPair _, _ -> 1
    | _, TwoPair _ -> -1
    | OnePair (v1, vs1), OnePair (v2, vs2) -> 
        match compare v1 v2 with
        | 0 -> compareValues vs1 vs2
        | x -> x
    | OnePair _, _ -> 1
    | _, OnePair _ -> -1
    | HighCard vs1, HighCard vs2 -> compareValues vs1 vs2

let private valueCounts (hand: Hand) =
    hand
    |> List.groupBy (fun card -> card.Value)
    |> List.map (fun (value, cards) -> (value, List.length cards))
    |> List.sortByDescending snd
    |> List.map snd

let private isStraight (hand: Hand) =
    let sortedValues = 
        hand 
        |> List.map (fun card -> card.Value)
        |> List.sort
        |> List.distinct
    match sortedValues with
    | [Two; Three; Four; Five; Ace] -> true
    | _ -> 
        sortedValues
        |> List.pairwise
        |> List.forall (fun (v1, v2) -> match v1, v2 with
                                        | Ace, Two -> true
                                        | v1, v2 -> compare v1 v2 = -1)

let private isFlush (hand: Hand) =
    hand
    |> List.map (fun card -> card.Suit)
    |> List.distinct
    |> List.length = 1

let private handRank (hand: Hand) =
    let counts = valueCounts hand
    match counts with
    | [4; _] -> FourOfAKind (hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 4) |> fst)).Value, hand |> List.filter (fun card -> card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 4) |> fst)).Value)
    | [3; 2] -> FullHouse ((hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 3) |> fst)).Value), (hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value)
    | _ when isFlush hand && isStraight hand -> 
        match hand |> List.map (fun card -> card.Value) |> List.max with
        | Ace -> RoyalFlush
        | v -> StraightFlush (hand |> List.map (fun card -> card.Value) |> List.sort)
    | _ when isFlush hand -> Flush (hand |> List.map (fun card -> card.Value) |> List.sort)
    | _ when isStraight hand -> Straight (hand |> List.map (fun card -> card.Value) |> List.sort)
    | [3; _; _] -> ThreeOfAKind ((hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 3) |> fst)).Value), hand |> List.filter (fun card -> card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 3) |> fst)).Value)
    | [2; 2; _] -> TwoPair ((hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value), (hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2 && card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value)).Value, hand |> List.filter (fun card -> card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value |> List.filter (fun card -> card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2 && card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value)).Value)
    | [2; _; _; _] -> OnePair ((hand |> List.find (fun card -> card.Value = (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value), hand |> List.filter (fun card -> card.Value <> (hand |> List.groupBy (fun card -> card.Value) |> List.find (fun (_, c) -> c = 2) |> fst)).Value)
    | _ -> HighCard (hand |> List.map (fun card -> card.Value) |> List.sort)

let bestHands (hands: Hand list) =
    hands
    |> List.map (fun hand -> (hand, handRank hand))
    |> List.sortByDescending snd
    |> List.groupBy snd
    |> List.head
    |> snd
    |> List.map fst