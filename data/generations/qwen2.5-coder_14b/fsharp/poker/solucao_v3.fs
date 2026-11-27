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

let sortHand hand = List.sortBy (fun card -> card.Value) hand

let isRoyalFlush hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    let suits = List.map (fun card -> card.Suit) sortedHand
    let uniqueSuits = List.distinct suits
    values = [Ace; King; Queen; Jack; Ten] && List.length uniqueSuits = 1

let isStraightFlush hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    let suits = List.map (fun card -> card.Suit) sortedHand
    let uniqueSuits = List.distinct suits
    let isStraight = List.forall2 (fun v1 v2 -> compareValues v1 v2 = -1) values (List.tail values)
    isStraight && List.length uniqueSuits = 1

let isFourOfAKind hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 4) grouped

let isFullHouse hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    let lengths = List.map (fun (_, cards) -> List.length cards) grouped
    lengths = [3; 2] || lengths = [2; 3]

let isFlush hand =
    let suits = List.map (fun card -> card.Suit) hand
    let uniqueSuits = List.distinct suits
    List.length uniqueSuits = 1

let isStraight hand =
    let sortedHand = sortHand hand
    let values = List.map (fun card -> card.Value) sortedHand
    List.forall2 (fun v1 v2 -> compareValues v1 v2 = -1) values (List.tail values)

let isThreeOfAKind hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 3) grouped

let isTwoPair hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    let lengths = List.map (fun (_, cards) -> List.length cards) grouped
    lengths = [2; 2; 1]

let isOnePair hand =
    let grouped = List.groupBy (fun card -> card.Value) hand
    List.exists (fun (_, cards) -> List.length cards = 2) grouped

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
    let rankedHands = List.map (fun hand -> handRank hand, hand) hands
    let maxRank = List.maxBy fst rankedHands |> fst
    List.filter (fun (rank, _) -> rank = maxRank) rankedHands |> List.map snd