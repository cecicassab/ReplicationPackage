module Poker

type Suit = Club | Diamond | Heart | Spade

type Value = 
    | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten
    | Jack | Queen | King | Ace

type Card = { Suit: Suit; Value: Value }

type Hand = Card list

let compareValues v1 v2 =
    match v1, v2 with
    | Ace, Ace -> 0
    | Ace, _ -> 1
    | _, Ace -> -1
    | v1, v2 -> compare (System.Enum.Parse(typeof<Value>, v1.ToString())) (System.Enum.Parse(typeof<Value>, v2.ToString()))

let sortHand hand =
    hand |> List.sortBy (fun card -> card.Value)

let isRoyalFlush hand =
    let sortedHand = sortHand hand
    let sameSuit = List.forall (fun card -> card.Suit = sortedHand.[0].Suit) sortedHand
    let values = List.map (fun card -> card.Value) sortedHand
    sameSuit && values = [Ace; King; Queen; Jack; Ten]

let isStraightFlush hand =
    let sortedHand = sortHand hand
    let sameSuit = List.forall (fun card -> card.Suit = sortedHand.[0].Suit) sortedHand
    let values = List.map (fun card -> card.Value) sortedHand
    sameSuit && List.forall2 (fun v1 v2 -> compareValues v1 v2 = -1) values (List.tail values)

let isFourOfAKind hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    List.exists (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 4) values

let isFullHouse hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    let twoPair = List.exists (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 2) values
    let threePair = List.exists (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 3) values
    twoPair && threePair

let isFlush hand =
    let sortedHand = sortHand hand
    List.forall (fun card -> card.Suit = sortedHand.[0].Suit) sortedHand

let isStraight hand =
    let sortedHand = sortHand hand
    List.forall2 (fun v1 v2 -> compareValues v1 v2 = -1) (List.map (fun card -> card.Value) sortedHand) (List.tail (List.map (fun card -> card.Value) sortedHand))

let isThreeOfAKind hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    List.exists (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 3) values

let isTwoPair hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    List.length (List.filter (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 2) values) = 2

let isOnePair hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    List.exists (fun v -> List.filter (fun card -> card.Value = v) sortedHand |> List.length = 2) values

let isHighCard hand =
    true

let handRank hand =
    if isRoyalFlush hand then 10
    elif isStraightFlush hand then 9
    elif isFourOfAKind hand then 8
    elif isFullHouse hand then 7
    elif isFlush hand then 6
    elif isStraight hand then 5
    elif isThreeOfAKind hand then 4
    elif isTwoPair hand then 3
    elif isOnePair hand then 2
    else 1

let bestHands hands =
    hands |> List.maxBy handRank