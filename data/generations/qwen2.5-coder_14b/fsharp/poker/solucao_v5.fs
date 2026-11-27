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

let isRoyalFlush hand =
    let suits = hand |> List.map (fun card -> card.Suit)
    let values = hand |> List.map (fun card -> card.Value)
    let isSameSuit = suits |> List.forall (fun suit -> suit = List.head suits)
    let isConsecutive = values |> List.sortWith compareValues |> List.pairwise |> List.forall (fun (v1, v2) -> compareValues v1 v2 = -1)
    isSameSuit && isConsecutive && List.contains Ace values

let isStraightFlush hand =
    let suits = hand |> List.map (fun card -> card.Suit)
    let values = hand |> List.map (fun card -> card.Value)
    let isSameSuit = suits |> List.forall (fun suit -> suit = List.head suits)
    let isConsecutive = values |> List.sortWith compareValues |> List.pairwise |> List.forall (fun (v1, v2) -> compareValues v1 v2 = -1)
    isSameSuit && isConsecutive

let isFourOfAKind hand =
    let values = hand |> List.map (fun card -> card.Value)
    values |> List.groupBy id |> List.exists (fun (_, group) -> List.length group = 4)

let isFullHouse hand =
    let values = hand |> List.map (fun card -> card.Value)
    let grouped = values |> List.groupBy id
    List.exists (fun (_, group) -> List.length group = 3) grouped && List.exists (fun (_, group) -> List.length group = 2) grouped

let isFlush hand =
    let suits = hand |> List.map (fun card -> card.Suit)
    suits |> List.forall (fun suit -> suit = List.head suits)

let isStraight hand =
    let values = hand |> List.map (fun card -> card.Value)
    values |> List.sortWith compareValues |> List.pairwise |> List.forall (fun (v1, v2) -> compareValues v1 v2 = -1)

let isThreeOfAKind hand =
    let values = hand |> List.map (fun card -> card.Value)
    values |> List.groupBy id |> List.exists (fun (_, group) -> List.length group = 3)

let isTwoPair hand =
    let values = hand |> List.map (fun card -> card.Value)
    let grouped = values |> List.groupBy id
    List.filter (fun (_, group) -> List.length group = 2) grouped |> List.length = 2

let isOnePair hand =
    let values = hand |> List.map (fun card -> card.Value)
    values |> List.groupBy id |> List.exists (fun (_, group) -> List.length group = 2)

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