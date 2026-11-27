module Poker

type Suit = Club | Diamond | Heart | Spade

type Value = Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King | Ace

type Card = { Value: Value; Suit: Suit }

type Hand = Card list

let compareValues v1 v2 =
    match v1, v2 with
    | Two, Two -> 0
    | Two, _ -> -1
    | _, Two -> 1
    | Three, Three -> 0
    | Three, _ -> -1
    | _, Three -> 1
    | Four, Four -> 0
    | Four, _ -> -1
    | _, Four -> 1
    | Five, Five -> 0
    | Five, _ -> -1
    | _, Five -> 1
    | Six, Six -> 0
    | Six, _ -> -1
    | _, Six -> 1
    | Seven, Seven -> 0
    | Seven, _ -> -1
    | _, Seven -> 1
    | Eight, Eight -> 0
    | Eight, _ -> -1
    | _, Eight -> 1
    | Nine, Nine -> 0
    | Nine, _ -> -1
    | _, Nine -> 1
    | Ten, Ten -> 0
    | Ten, _ -> -1
    | _, Ten -> 1
    | Jack, Jack -> 0
    | Jack, _ -> -1
    | _, Jack -> 1
    | Queen, Queen -> 0
    | Queen, _ -> -1
    | _, Queen -> 1
    | King, King -> 0
    | King, _ -> -1
    | _, King -> 1
    | Ace, Ace -> 0

let compareCards c1 c2 = compareValues c1.Value c2.Value

let isFlush hand =
    hand |> List.forall (fun card -> card.Suit = hand.[0].Suit)

let isStraight hand =
    let sortedHand = List.sortBy compareCards hand
    let values = sortedHand |> List.map (fun card -> card.Value)
    let isConsecutive = List.pairwise values |> List.forall (fun (v1, v2) -> compareValues v1 v2 = 1)
    isConsecutive && (values.[0] <> Two || values.[4] <> Ace)

let isRoyalFlush hand =
    isFlush hand && isStraight hand && hand |> List.forall (fun card -> card.Value >= Ten)

let isStraightFlush hand =
    isFlush hand && isStraight hand

let isFourOfAKind hand =
    let groups = hand |> List.groupBy (fun card -> card.Value) |> List.map snd
    groups |> List.exists (fun group -> List.length group = 4)

let isFullHouse hand =
    let groups = hand |> List.groupBy (fun card -> card.Value) |> List.map snd
    let threeOfAKind = groups |> List.exists (fun group -> List.length group = 3)
    let twoOfAKind = groups |> List.exists (fun group -> List.length group = 2)
    threeOfAKind && twoOfAKind

let isFlush hand =
    hand |> List.forall (fun card -> card.Suit = hand.[0].Suit)

let isStraight hand =
    let sortedHand = List.sortBy compareCards hand
    let values = sortedHand |> List.map (fun card -> card.Value)
    let isConsecutive = List.pairwise values |> List.forall (fun (v1, v2) -> compareValues v1 v2 = 1)
    isConsecutive && (values.[0] <> Two || values.[4] <> Ace)

let isThreeOfAKind hand =
    let groups = hand |> List.groupBy (fun card -> card.Value) |> List.map snd
    groups |> List.exists (fun group -> List.length group = 3)

let isTwoPair hand =
    let groups = hand |> List.groupBy (fun card -> card.Value) |> List.map snd
    groups |> List.filter (fun group -> List.length group = 2) |> List.length = 2

let isOnePair hand =
    let groups = hand |> List.groupBy (fun card -> card.Value) |> List.map snd
    groups |> List.exists (fun group -> List.length group = 2)

let rankHand hand =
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

let compareHands hand1 hand2 =
    let rank1 = rankHand hand1
    let rank2 = rankHand hand2
    if rank1 <> rank2 then rank1.CompareTo rank2
    else
        let sortedHand1 = List.sortBy compareCards hand1
        let sortedHand2 = List.sortBy compareCards hand2
        let compareCards card1 card2 = compareValues card1.Value card2.Value
        List.compareWith compareCards sortedHand1 sortedHand2

let bestHands hands =
    hands
    |> List.sortByDescending compareHands
    |> List.head