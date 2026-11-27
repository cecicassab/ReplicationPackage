module Poker

type Suit = Spades | Hearts | Diamonds | Clubs
type Value = Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King | Ace
type Card = { Value: Value; Suit: Suit }

type Hand = 
    | HighCard of Card
    | OnePair of Card * Card
    | TwoPair of Card * Card
    | ThreeOfAKind of Card
    | Straight of Card
    | Flush of Card
    | FullHouse of Card * Card
    | FourOfAKind of Card
    | StraightFlush of Card
    | RoyalFlush of Card

let compareValue v1 v2 =
    match v1, v2 with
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

let compareCards c1 c2 =
    compareValue c1.Value c2.Value

let isFlush hand =
    match hand with
    | Flush _ -> true
    | _ -> false

let isStraight hand =
    match hand with
    | Straight _ -> true
    | _ -> false

let isRoyalFlush hand =
    match hand with
    | RoyalFlush _ -> true
    | _ -> false

let isFourOfAKind hand =
    match hand with
    | FourOfAKind _ -> true
    | _ -> false

let isFullHouse hand =
    match hand with
    | FullHouse _ -> true
    | _ -> false

let isThreeOfAKind hand =
    match hand with
    | ThreeOfAKind _ -> true
    | _ -> false

let isTwoPair hand =
    match hand with
    | TwoPair _ -> true
    | _ -> false

let isOnePair hand =
    match hand with
    | OnePair _ -> true
    | _ -> false

let isHighCard hand =
    match hand with
    | HighCard _ -> true
    | _ -> false

let pickBestHand hands =
    let rec pickBestHand' hands bestHand =
        match hands with
        | [] -> bestHand
        | hand :: rest ->
            if isRoyalFlush hand then
                pickBestHand' rest (Some RoyalFlush)
            elif isFourOfAKind hand then
                pickBestHand' rest (Some FourOfAKind)
            elif isFullHouse hand then
                pickBestHand' rest (Some FullHouse)
            elif isFlush hand then
                pickBestHand' rest (Some Flush)
            elif isStraightFlush hand then
                pickBestHand' rest (Some StraightFlush)
            elif isStraight hand then
                pickBestHand' rest (Some Straight)
            elif isThreeOfAKind hand then
                pickBestHand' rest (Some ThreeOfAKind)
            elif isTwoPair hand then
                pickBestHand' rest (Some TwoPair)
            elif isOnePair hand then
                pickBestHand' rest (Some OnePair)
            else
                pickBestHand' rest bestHand
    pickBestHand' hands None