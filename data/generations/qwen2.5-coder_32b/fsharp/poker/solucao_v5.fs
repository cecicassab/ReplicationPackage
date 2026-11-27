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
    | Flush of Value list
    | FullHouse of Value * Value
    | FourOfAKind of Value * Value list
    | StraightFlush of Value list
    | RoyalFlush

let private compareHands (hand1: HandRank) (hand2: HandRank) =
    let rankOrder hand =
        match hand with
        | RoyalFlush -> 10
        | StraightFlush _ -> 9
        | FourOfAKind _ -> 8
        | FullHouse _ -> 7
        | Flush _ -> 6
        | Straight _ -> 5
        | ThreeOfAKind _ -> 4
        | TwoPair _ -> 3
        | OnePair _ -> 2
        | HighCard _ -> 1
    let compareValues (values1: Value list) (values2: Value list) =
        List.zip values1 values2
        |> List.tryFind (fun (v1, v2) -> v1 <> v2)
        |> Option.map (fun (v1, v2) -> compare v1 v2)
        |> Option.defaultValue 0
    match (hand1, hand2) with
    | (RoyalFlush, RoyalFlush) -> 0
    | (RoyalFlush, _) -> 1
    | (_, RoyalFlush) -> -1
    | (StraightFlush v1, StraightFlush v2) -> compareValues v1 v2
    | (StraightFlush _, _) -> 1
    | (_, StraightFlush _) -> -1
    | (FourOfAKind (v1, r1), FourOfAKind (v2, r2)) -> 
        match compare v1 v2 with
        | 0 -> compareValues r1 r2
        | x -> x
    | (FourOfAKind _, _) -> 1
    | (_, FourOfAKind _) -> -1
    | (FullHouse (v1, v2), FullHouse (v3, v4)) -> 
        match compare v1 v3 with
        | 0 -> compare v2 v4
        | x -> x
    | (FullHouse _, _) -> 1
    | (_, FullHouse _) -> -1
    | (Flush v1, Flush v2) -> compareValues v1 v2
    | (Flush _, _) -> 1
    | (_, Flush _) -> -1
    | (Straight v1, Straight v2) -> compareValues v1 v2
    | (Straight _, _) -> 1
    | (_, Straight _) -> -1
    | (ThreeOfAKind (v1, r1), ThreeOfAKind (v2, r2)) -> 
        match compare v1 v2 with
        | 0 -> compareValues r1 r2
        | x -> x
    | (ThreeOfAKind _, _) -> 1
    | (_, ThreeOfAKind _) -> -1
    | (TwoPair (v1, v2, r1), TwoPair (v3, v4, r2)) -> 
        match compare v1 v3 with
        | 0 -> match compare v2 v4 with
               | 0 -> compareValues r1 r2
               | x -> x
        | x -> x
    | (TwoPair _, _) -> 1
    | (_, TwoPair _) -> -1
    | (OnePair (v1, r1), OnePair (v2, r2)) -> 
        match compare v1 v2 with
        | 0 -> compareValues r1 r2
        | x -> x
    | (OnePair _, _) -> 1
    | (_, OnePair _) -> -1
    | (HighCard v1, HighCard v2) -> compareValues v1 v2

let private valueCounts (hand: Hand) =
    hand
    |> List.groupBy (fun card -> card.Value)
    |> List.map (fun (value, cards) -> (value, List.length cards))
    |> List.sortByDescending snd
    |> List.map snd

let private isStraight (hand: Hand) =
    let sortedValues = 
        hand 
        |> List.map (fun card -> card.Value)
        |> List.sort
        |> List.distinct
    match sortedValues with
    | [Two; Three; Four; Five; Ace] -> true
    | _ -> 
        sortedValues
        |> List.pairwise
        |> List.forall (fun (v1, v2) -> match (v1, v2) with
                                        | (Ace, Two) -> false
                                        | _ -> v2 = v1 + 1)

let private isFlush (hand: Hand) =
    hand
    |> List.map (fun card -> card.Suit)
    |> List.distinct
    |> List.length = 1

let private handRank (hand: Hand) =
    let counts = valueCounts hand
    let sortedValues = 
        hand 
        |> List.map (fun card -> card.Value)
        |> List.sortDescending
    match (counts, isStraight hand, isFlush hand) with
    | ([4; 1], _, _) -> FourOfAKind (List.head sortedValues, List.tail sortedValues)
    | ([3; 2], _, _) -> FullHouse (List.head sortedValues, List.head (List.tail sortedValues))
    | (_, true, true) -> if List.head sortedValues = Ace then RoyalFlush else StraightFlush sortedValues
    | (_, false, true) -> Flush sortedValues
    | (_, true, false) -> Straight sortedValues
    | ([3; 1; 1], _, _) -> ThreeOfAKind (List.head sortedValues, List.tail sortedValues)
    | ([2; 2; 1], _, _) -> TwoPair (List.head sortedValues, List.head (List.tail sortedValues), List.head (List.tail (List.tail sortedValues)) :: List.tail (List.tail (List.tail sortedValues)))
    | ([2; 1; 1; 1], _, _) -> OnePair (List.head sortedValues, List.tail sortedValues)
    | _ -> HighCard sortedValues

let bestHands (hands: Hand list) =
    hands
    |> List.map (fun hand -> (hand, handRank hand))
    |> List.sortWith (fun (_, rank1) (_, rank2) -> compareHands rank2 rank1)
    |> List.groupBy (fun (_, rank) -> rank)
    |> List.head
    |> snd
    |> List.map fst