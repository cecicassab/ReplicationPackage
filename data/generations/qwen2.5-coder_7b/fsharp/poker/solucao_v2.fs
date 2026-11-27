module Poker

type Suit = Club | Diamond | Heart | Spade
type Rank = Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King | Ace

type Card = { Suit: Suit; Rank: Rank }

type Hand = Card list

let compareRanks r1 r2 =
    match r1, r2 with
    | Ace, _ -> 1
    | _, Ace -> -1
    | King, _ -> 1
    | _, King -> -1
    | Queen, _ -> 1
    | _, Queen -> -1
    | Jack, _ -> 1
    | _, Jack -> -1
    | Ten, _ -> 1
    | _, Ten -> -1
    | Nine, _ -> 1
    | _, Nine -> -1
    | Eight, _ -> 1
    | _, Eight -> -1
    | Seven, _ -> 1
    | _, Seven -> -1
    | Six, _ -> 1
    | _, Six -> -1
    | Five, _ -> 1
    | _, Five -> -1
    | Four, _ -> 1
    | _, Four -> -1
    | Three, _ -> 1
    | _, Three -> -1
    | Two, _ -> 1
    | _, Two -> -1

let isStraightFlush hand =
    let suits = hand |> List.map (fun card -> card.Suit)
    let ranks = hand |> List.map (fun card -> card.Rank)
    let sortedRanks = List.sort ranks
    let isFlush = suits |> List.distinct |> List.length = 1
    let isStraight = sortedRanks |> List.pairwise |> List.forall (fun (r1, r2) -> compareRanks r1 r2 = 1)
    isFlush && isStraight

let isFourOfAKind hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let rankCounts = ranks |> List.groupBy id |> List.map (fun (rank, count) -> (rank, List.length count))
    rankCounts |> List.exists (fun (_, count) -> count = 4)

let isFullHouse hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let rankCounts = ranks |> List.groupBy id |> List.map (fun (rank, count) -> (rank, List.length count))
    let hasThreeOfAKind = rankCounts |> List.exists (fun (_, count) -> count = 3)
    let hasPair = rankCounts |> List.exists (fun (_, count) -> count = 2)
    hasThreeOfAKind && hasPair

let isFlush hand =
    let suits = hand |> List.map (fun card -> card.Suit)
    suits |> List.distinct |> List.length = 1

let isStraight hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let sortedRanks = List.sort ranks
    let isStraight = sortedRanks |> List.pairwise |> List.forall (fun (r1, r2) -> compareRanks r1 r2 = 1)
    isStraight

let isThreeOfAKind hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let rankCounts = ranks |> List.groupBy id |> List.map (fun (rank, count) -> (rank, List.length count))
    rankCounts |> List.exists (fun (_, count) -> count = 3)

let isTwoPair hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let rankCounts = ranks |> List.groupBy id |> List.map (fun (rank, count) -> (rank, List.length count))
    let pairs = rankCounts |> List.filter (fun (_, count) -> count = 2)
    pairs |> List.length = 2

let isPair hand =
    let ranks = hand |> List.map (fun card -> card.Rank)
    let rankCounts = ranks |> List.groupBy id |> List.map (fun (rank, count) -> (rank, List.length count))
    rankCounts |> List.exists (fun (_, count) -> count = 2)

let evaluateHand hand =
    if isStraightFlush hand then "Straight Flush"
    elif isFourOfAKind hand then "Four of a Kind"
    elif isFullHouse hand then "Full House"
    elif isFlush hand then "Flush"
    elif isStraight hand then "Straight"
    elif isThreeOfAKind hand then "Three of a Kind"
    elif isTwoPair hand then "Two Pair"
    elif isPair hand then "Pair"
    else "High Card"

let bestHands hands =
    hands
    |> List.groupBy evaluateHand
    |> List.map snd
    |> List.map List.maxBy (fun hand -> hand |> List.map (fun card -> compareRanks card.Rank Ace))
    |> List.sortByDescending (fun hand -> hand |> List.map (fun card -> compareRanks card.Rank Ace))