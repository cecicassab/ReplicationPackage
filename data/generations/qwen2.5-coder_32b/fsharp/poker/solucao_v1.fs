module Poker

type Suit = 
    | Hearts
    | Diamonds
    | Clubs
    | Spades

type Value = 
    | Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten
    | Jack | Queen | King | Ace

type Card = { Value: Value; Suit: Suit }

type Hand = Card list

type HandRank = 
    | HighCard of Value list
    | OnePair of Value * Value list
    | TwoPair of Value * Value * Value list
    | ThreeOfAKind of Value * Value list
    | Straight of Value list
    | Flush of Suit * Value list
    | FullHouse of Value * Value
    | FourOfAKind of Value * Value list
    | StraightFlush of Suit * Value list
    | RoyalFlush of Suit

let private compareHands (hand1: HandRank) (hand2: HandRank) =
    let compareValues (values1: Value list) (values2: Value list) =
        List.zip values1 values2
        |> List.tryFind (fun (v1, v2) -> compare v1 v2 <> 0)
        |> Option.map (fun (v1, v2) -> compare v1 v2)
        |> Option.defaultValue 0

    match hand1, hand2 with
    | HighCard values1, HighCard values2 -> compareValues values1 values2
    | OnePair (v1, rest1), OnePair (v2, rest2) -> 
        let cmp = compare v1 v2
        if cmp <> 0 then cmp else compareValues rest1 rest2
    | TwoPair (v1, v2, rest1), TwoPair (w1, w2, rest2) -> 
        let cmp = compare v1 w1
        if cmp <> 0 then cmp else 
        let cmp = compare v2 w2
        if cmp <> 0 then cmp else compareValues rest1 rest2
    | ThreeOfAKind (v1, rest1), ThreeOfAKind (v2, rest2) -> 
        let cmp = compare v1 v2
        if cmp <> 0 then cmp else compareValues rest1 rest2
    | Straight values1, Straight values2 -> compareValues values1 values2
    | Flush (_, values1), Flush (_, values2) -> compareValues values1 values2
    | FullHouse (v1, v2), FullHouse (w1, w2) -> 
        let cmp = compare v1 w1
        if cmp <> 0 then cmp else compare v2 w2
    | FourOfAKind (v1, rest1), FourOfAKind (v2, rest2) -> 
        let cmp = compare v1 v2
        if cmp <> 0 then cmp else compareValues rest1 rest2
    | StraightFlush (_, values1), StraightFlush (_, values2) -> compareValues values1 values2
    | RoyalFlush _, RoyalFlush _ -> 0
    | (RoyalFlush _), _ -> 1
    | _, (RoyalFlush _) -> -1
    | (StraightFlush _), _ -> 1
    | _, (StraightFlush _) -> -1
    | (FourOfAKind _), _ -> 1
    | _, (FourOfAKind _) -> -1
    | (FullHouse _), _ -> 1
    | _, (FullHouse _) -> -1
    | (Flush _), _ -> 1
    | _, (Flush _) -> -1
    | (Straight _), _ -> 1
    | _, (Straight _) -> -1
    | (ThreeOfAKind _), _ -> 1
    | _, (ThreeOfAKind _) -> -1
    | (TwoPair _), _ -> 1
    | _, (TwoPair _) -> -1
    | (OnePair _), _ -> 1
    | _, (OnePair _) -> -1

let private isStraight (values: Value list) =
    let sortedValues = List.sort values
    match sortedValues with
    | [Two; Three; Four; Five; Ace] -> true
    | _ -> 
        List.pairwise sortedValues
        |> List.forall (fun (v1, v2) -> match v1, v2 with
                                       | Ace, Two -> true
                                       | v1, v2 -> compare v1 v2 = -1 && compare v2 (nextValue v1) = 0)

let private nextValue (value: Value) =
    match value with
    | Two -> Three
    | Three -> Four
    | Four -> Five
    | Five -> Six
    | Six -> Seven
    | Seven -> Eight
    | Eight -> Nine
    | Nine -> Ten
    | Ten -> Jack
    | Jack -> Queen
    | Queen -> King
    | King -> Ace
    | Ace -> Two

let private rankHand (hand: Hand) =
    let values = hand |> List.map (fun card -> card.Value) |> List.sort
    let suits = hand |> List.map (fun card -> card.Suit)
    let valueCounts = values |> List.countBy id |> List.sortByDescending snd
    let isFlush = List.distinct suits |> List.length = 1

    match valueCounts with
    | [(v1, 4); _] -> FourOfAKind (v1, values)
    | [(v1, 3); (v2, 2)] -> FullHouse (v1, v2)
    | [(v1, 3); _] -> ThreeOfAKind (v1, values)
    | [(v1, 2); (v2, 2); _] -> TwoPair (v1, v2, values)
    | [(v1, 2); _] -> OnePair (v1, values)
    | _ -> 
        if isStraight values then
            if isFlush then
                if values = [Ten; Jack; Queen; King; Ace] then RoyalFlush (List.head suits)
                else StraightFlush (List.head suits, values)
            else Straight values
        elif isFlush then Flush (List.head suits, values)
        else HighCard values

let bestHands (hands: Hand list) =
    hands
    |> List.map (fun hand -> (hand, rankHand hand))
    |> List.sortByDescending snd
    |> List.groupBy snd
    |> List.head
    |> snd
    |> List.map fst