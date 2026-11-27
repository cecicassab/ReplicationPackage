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

let compareHands hand1 hand2 =
    let sortedHand1 = List.sortBy (fun card -> card.Rank) hand1
    let sortedHand2 = List.sortBy (fun card -> card.Rank) hand2
    let rec compareCards cards1 cards2 =
        match cards1, cards2 with
        | [], [] -> 0
        | c1 :: cs1, c2 :: cs2 -> 
            let result = compareRanks c1.Rank c2.Rank
            if result <> 0 then result else compareCards cs1 cs2
    compareCards sortedHand1 sortedHand2