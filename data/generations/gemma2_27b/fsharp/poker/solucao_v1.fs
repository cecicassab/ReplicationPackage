module Poker

type Suit = Hearts | Diamonds | Clubs | Spades
type Value = Ace | King | Queen | Jack | Ten | Nine | Eight | Seven | Six | Five | Four | Three | Two
type Card = { Suit: Suit; Value: Value }

let isStraightFlush (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let isConsecutive values =
        let rec loop prev = function
            | [] -> true
            | v :: rest ->
                if v = prev + 1 then loop v rest
                else false
        loop (int (List.head sortedHand |> fun c -> c.Value)) (List.tail sortedHand |> List.map (fun c -> int c.Value))
    isConsecutive (List.map (fun c -> int c.Value) sortedHand) &&
    hand |> List.forall (fun c -> c.Suit = hand.[0].Suit)

let isFourOfAKind (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.exists (fun (_, cards) -> List.length cards = 4)

let isFullHouse (hand: Card list) =
    let groups = hand |> List.groupBy (fun c -> c.Value)
    List.length groups = 2 && (List.exists (fun (_, cards) -> List.length cards = 3) groups)

let isFlush (hand: Card list) =
    hand |> List.forall (fun c -> c.Suit = hand.[0].Suit)

let isStraight (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun c -> int c.Value)
    let isConsecutive values =
        let rec loop prev = function
            | [] -> true
            | v :: rest ->
                if v = prev + 1 then loop v rest
                else false
        loop (int (List.head sortedHand |> fun c -> c.Value)) (List.tail sortedHand |> List.map (fun c -> int c.Value))
    isConsecutive (List.map (fun c -> int c.Value) sortedHand)

let isThreeOfAKind (hand: Card list) =
    hand |> List.groupBy (fun c -> c.Value) |> List.exists (fun (_, cards) -> List.length cards = 3)

let isTwoPair (hand: Card list) =
    let groups = hand |> List.groupBy (fun c -> c.Value)
    List.length groups = 3 && (List.exists (fun (_, cards) -> List.length cards = 2) groups)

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
        | "High Card" -> 0
    )
    |> List.map snd