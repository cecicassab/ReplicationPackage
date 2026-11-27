module Poker

type Suit = Hearts | Diamonds | Clubs | Spades
type Value = Ace | King | Queen | Jack | Ten | Nine | Eight | Seven | Six | Five | Four | Three | Two
type Card = { Suit: Suit; Value: Value }

let isStraightFlush hand =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let isConsecutive cards =
        List.zip cards (List.tail cards)
        |> List.forall (fun (c1, c2) -> int c1.Value + 1 = int c2.Value)
    let isSameSuit cards = List.forall (fun c -> c.Suit = hand.[0].Suit) hand
    isConsecutive sortedHand && isSameSuit sortedHand

let isFourOfAKind hand =
    hand
    |> List.groupBy (fun c -> c.Value)
    |> List.exists (fun (_, cards) -> List.length cards = 4)

let isFullHouse hand =
    hand
    |> List.groupBy (fun c -> c.Value)
    |> List.map (fun (_, cards) -> List.length cards)
    |> List.sort
    |> fun sortedLengths -> sortedLengths = [2; 3]

let isFlush hand =
    let isSameSuit cards = List.forall (fun c -> c.Suit = hand.[0].Suit) hand
    isSameSuit hand

let isStraight hand =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let isConsecutive cards =
        List.zip cards (List.tail cards)
        |> List.forall (fun (c1, c2) -> int c1.Value + 1 = int c2.Value)
    isConsecutive sortedHand

let isThreeOfAKind hand =
    hand
    |> List.groupBy (fun c -> c.Value)
    |> List.exists (fun (_, cards) -> List.length cards = 3)

let isTwoPair hand =
    hand
    |> List.groupBy (fun c -> c.Value)
    |> List.filter (fun (_, cards) -> List.length cards = 2)
    |> List.length = 2

let isOnePair hand =
    hand
    |> List.groupBy (fun c -> c.Value)
    |> List.exists (fun (_, cards) -> List.length cards = 2)

let getBestHand hands =
    hands
    |> List.map (fun hand ->
        match hand with
        | hand when isStraightFlush hand -> "Straight Flush"
        | hand when isFourOfAKind hand -> "Four of a Kind"
        | hand when isFullHouse hand -> "Full House"
        | hand when isFlush hand -> "Flush"
        | hand when isStraight hand -> "Straight"
        | hand when isThreeOfAKind hand -> "Three of a Kind"
        | hand when isTwoPair hand -> "Two Pair"
        | hand when isOnePair hand -> "One Pair"
        | _ -> "High Card"
    )
    |> List.zip hands
    |> List.sortBy (fun (hand, handType) ->
        match handType with
        | "Straight Flush" -> 8
        | "Four of a Kind" -> 7
        | "Full House" -> 6
        | "Flush" -> 5
        | "Straight" -> 4
        | "Three of a Kind" -> 3
        | "Two Pair" -> 2
        | "One Pair" -> 1
        | _ -> 0
    )
    |> List.map snd