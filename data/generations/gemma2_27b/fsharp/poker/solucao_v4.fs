module Poker

type Suit = Hearts | Diamonds | Clubs | Spades
type Value = Ace | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King

type Card = { Suit: Suit; Value: Value }

let isFlush (hand: Card list) =
    hand |> List.forall (fun c -> c.Suit = hand.[0].Suit)

let isStraight (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let rec isConsecutive values =
        match values with
        | [v] -> true
        | v1 :: v2 :: rest -> (int v2 - int v1 = 1) && isConsecutive (v2 :: rest)
        | _ -> false
    isConsecutive (sortedHand |> List.map (fun c -> c.Value))

let isStraightFlush (hand: Card list) =
    isFlush hand && isStraight hand

let isFourOfAKind (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.exists (fun (_, cards) -> List.length cards = 4)

let isFullHouse (hand: Card list) =
    let groups = hand |> List.groupBy (fun c -> c.Value)
    groups |> List.length = 2 && (groups |> List.exists (fun (_, cards) -> List.length cards = 3))

let isThreeOfAKind (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.exists (fun (_, cards) -> List.length cards = 3)

let isTwoPair (hand: Card list) =
    let groups = hand |> List.groupBy (fun c -> c.Value)
    groups |> List.length = 3 && (groups |> List.forall (fun (_, cards) -> List.length cards = 2))

let isOnePair (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.exists (fun (_, cards) -> List.length cards = 2)

let getBestHand (hands: Card list list) =
    hands
    |> List.map (fun hand ->
        match hand with
        | _ when isStraightFlush hand -> "Straight Flush"
        | _ when isFourOfAKind hand -> "Four of a Kind"
        | _ when isFullHouse hand -> "Full House"
        | _ when isFlush hand -> "Flush"
        | _ when isStraight hand -> "Straight"
        | _ when isThreeOfAKind hand -> "Three of a Kind"
        | _ when isTwoPair hand -> "Two Pair"
        | _ when isOnePair hand -> "One Pair"
        | _ -> "High Card")
    |> List.maxBy (fun hand -> match hand with
                                | "Straight Flush" -> 8
                                | "Four of a Kind" -> 7
                                | "Full House" -> 6
                                | "Flush" -> 5
                                | "Straight" -> 4
                                | "Three of a Kind" -> 3
                                | "Two Pair" -> 2
                                | "One Pair" -> 1
                                | _ -> 0)