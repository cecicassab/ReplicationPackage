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
    | Ace, _ -> -1
    | _, Ace -> 1
    | v1, v2 -> compare (System.Enum.Parse(typeof<Value>, v1.ToString())) (System.Enum.Parse(typeof<Value>, v2.ToString()))

let isStraightFlush hand =
    let sortedHand = List.sortBy (fun card -> card.Value) hand
    let isStraight = List.forall2 (fun c1 c2 -> compareValues c1.Value c2.Value = -1) sortedHand (List.tail sortedHand)
    let isFlush = List.forall (fun card -> card.Suit = (List.head sortedHand).Suit) sortedHand
    isStraight && isFlush

let isFourOfAKind hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 4) grouped

let isFullHouse hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 3) grouped && List.exists (fun (_, cards) -> List.length cards = 2) grouped

let isFlush hand =
    List.forall (fun card -> card.Suit = (List.head hand).Suit) hand

let isStraight hand =
    let sortedHand = List.sortBy (fun card -> card.Value) hand
    List.forall2 (fun c1 c2 -> compareValues c1.Value c2.Value = -1) sortedHand (List.tail sortedHand)

let isThreeOfAKind hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 3) grouped

let isTwoPair hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.filter (fun (_, cards) -> List.length cards = 2) grouped |> List.length = 2

let isOnePair hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 2) grouped

let handRank hand =
    if isStraightFlush hand then 9
    elif isFourOfAKind hand then 8
    elif isFullHouse hand then 7
    elif isFlush hand then 6
    elif isStraight hand then 5
    elif isThreeOfAKind hand then 4
    elif isTwoPair hand then 3
    elif isOnePair hand then 2
    else 1

let bestHands hands =
    let rankedHands = List.map (fun hand -> hand, handRank hand) hands
    let maxRank = List.maxBy snd rankedHands |> snd
    List.filter (fun (_, rank) -> rank = maxRank) rankedHands |> List.map fst