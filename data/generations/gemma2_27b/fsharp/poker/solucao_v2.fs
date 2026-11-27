module Poker

type Suit = Hearts | Diamonds | Clubs | Spades
type Value = Ace | King | Queen | Jack | Ten | Nine | Eight | Seven | Six | Five | Four | Three | Two
type Card = { Suit: Suit; Value: Value }

let isFlush (hand: Card list) =
    hand |> List.forall (fun c -> c.Suit = hand.[0].Suit)

let isStraight (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let values = sortedHand |> List.map (fun c -> int c.Value)
    values = List.range (values.[0]) (values.[0] + 4)

let countValueOccurrences (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.map (fun (v, cards) -> (v, List.length cards))

let isFourOfAKind (hand: Card list) =
    hand |> countValueOccurrences |> List.exists (fun (v, count) -> count = 4)

let isThreeOfAKind (hand: Card list) =
    hand |> countValueOccurrences |> List.exists (fun (v, count) -> count = 3)

let isTwoPair (hand: Card list) =
    hand |> countValueOccurrences |> List.filter (fun (v, count) -> count = 2) |> List.length = 2

let isOnePair (hand: Card list) =
    hand |> countValueOccurrences |> List.exists (fun (v, count) -> count = 2)

let evaluateHand (hand: Card list) =
    if isStraight hand && isFlush hand then "Straight Flush"
    elif isFourOfAKind hand then "Four of a Kind"
    elif isThreeOfAKind hand && isOnePair hand then "Full House"
    elif isFlush hand then "Flush"
    elif isStraight hand then "Straight"
    elif isThreeOfAKind hand then "Three of a Kind"
    elif isTwoPair hand then "Two Pair"
    elif isOnePair hand then "One Pair"
    else "High Card"

let bestHand (hands: Card list list) =
    hands |> List.map evaluateHand |> List.zip hands |> List.maxBy (fun (handType, _) -> match handType with
        | "Straight Flush" -> 9
        | "Four of a Kind" -> 8
        | "Full House" -> 7
        | "Flush" -> 6
        | "Straight" -> 5
        | "Three of a Kind" -> 4
        | "Two Pair" -> 3
        | "One Pair" -> 2
        | _ -> 1)