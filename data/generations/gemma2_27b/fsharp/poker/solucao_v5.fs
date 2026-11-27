module Poker

type Suit = Hearts | Diamonds | Clubs | Spades
type Value = Ace | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King

type Card = { Suit: Suit; Value: Value }

let isStraightFlush (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun card -> card.Value)
    let isConsecutive values =
        let rec loop prev = function
            | [] -> true
            | head :: tail ->
                match prev with
                | None -> loop (Some head) tail
                | Some prevValue ->
                    if prevValue + 1 = head then loop (Some head) tail
                    else false
        loop None values
    isConsecutive (List.map (fun card -> int card.Value) sortedHand) &&
    hand |> List.forall (fun card -> card.Suit = hand.[0].Suit)

let isFourOfAKind (hand: Card list) =
    hand |> List.groupBy (fun card -> card.Value)
         |> List.exists (fun (_, cards) -> List.length cards = 4)

let isFullHouse (hand: Card list) =
    let groups = hand |> List.groupBy (fun card -> card.Value)
    List.length groups = 2 &&
    (List.exists (fun (_, cards) -> List.length cards = 3) groups) &&
    (List.exists (fun (_, cards) -> List.length cards = 2) groups)

let isFlush (hand: Card list) =
    hand |> List.forall (fun card -> card.Suit = hand.[0].Suit)

let isStraight (hand: Card list) =
    let sortedHand = hand |> List.sortBy (fun card -> card.Value)
    let isConsecutive values =
        let rec loop prev = function
            | [] -> true
            | head :: tail ->
                match prev with
                | None -> loop (Some head) tail
                | Some prevValue ->
                    if prevValue + 1 = head then loop (Some head) tail
                    else false
        loop None values
    isConsecutive (List.map (fun card -> int card.Value) sortedHand)

let isThreeOfAKind (hand: Card list) =
    hand |> List.groupBy (fun card -> card.Value)
         |> List.exists (fun (_, cards) -> List.length cards = 3)

let isTwoPair (hand: Card list) =
    let groups = hand |> List.groupBy (fun card -> card.Value)
    List.length groups = 3 &&
    (List.exists (fun (_, cards) -> List.length cards = 2) groups) &&
    (List.exists (fun (_, cards) -> List.length cards = 2) groups)

let isOnePair (hand: Card list) =
    hand |> List.groupBy (fun card -> card.Value)
         |> List.exists (fun (_, cards) -> List.length cards = 2)

let bestHand (hands: Card list list) =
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
    |> List.maxBy (fun hand -> match hand with
                                | "Straight Flush" -> 9
                                | "Four of a Kind" -> 8
                                | "Full House" -> 7
                                | "Flush" -> 6
                                | "Straight" -> 5
                                | "Three of a Kind" -> 4
                                | "Two Pair" -> 3
                                | "One Pair" -> 2
                                | "High Card" -> 1)