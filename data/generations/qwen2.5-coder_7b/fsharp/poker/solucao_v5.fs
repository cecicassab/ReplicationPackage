module Poker

type Suit = Club | Diamond | Heart | Spade
type Rank = Two | Three | Four | Five | Six | Seven | Eight | Nine | Ten | Jack | Queen | King | Ace
type Card = { Rank: Rank; Suit: Suit }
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

let compareCards c1 c2 = compareRanks c1.Rank c2.Rank

let isFlush hand =
    hand |> List.forall (fun card -> card.Suit = hand.[0].Suit)

let isStraight hand =
    let ranks = hand |> List.map (fun card -> card.Rank) |> List.sort
    let straightRanks = [ Two; Three; Four; Five; Six; Seven; Eight; Nine; Ten; Jack; Queen; King; Ace ]
    let isConsecutive ranks = List.forall2 (fun r1 r2 -> compareRanks r1 r2 = 1) ranks (List.tail ranks)
    isConsecutive ranks || (List.head ranks = Two && List.last ranks = Ace)

let isFourOfAKind hand =
    let rankCounts = hand |> List.groupBy (fun card -> card.Rank) |> List.map (fun (_, cards) -> List.length cards)
    List.contains 4 rankCounts

let isFullHouse hand =
    let rankCounts = hand |> List.groupBy (fun card -> card.Rank) |> List.map (fun (_, cards) -> List.length cards)
    List.contains 3 rankCounts && List.contains 2 rankCounts

let isThreeOfAKind hand =
    let rankCounts = hand |> List.groupBy (fun card -> card.Rank) |> List.map (fun (_, cards) -> List.length cards)
    List.contains 3 rankCounts

let isTwoPair hand =
    let rankCounts = hand |> List.groupBy (fun card -> card.Rank) |> List.map (fun (_, cards) -> List.length cards)
    List.filter (fun count -> count = 2) rankCounts |> List.length = 2

let isOnePair hand =
    let rankCounts = hand |> List.groupBy (fun card -> card.Rank) |> List.map (fun (_, cards) -> List.length cards)
    List.contains 2 rankCounts

let isHighCard hand = true

let handRank hand =
    if isFourOfAKind hand then 7
    elif isFullHouse hand then 6
    elif isFlush hand then 5
    elif isStraight hand then 4
    elif isThreeOfAKind hand then 3
    elif isTwoPair hand then 2
    elif isOnePair hand then 1
    else 0

let compareHands hand1 hand2 =
    let rank1 = handRank hand1
    let rank2 = handRank hand2
    if rank1 <> rank2 then rank1.CompareTo rank2
    else
        let sortedHand1 = hand1 |> List.sortWith compareCards
        let sortedHand2 = hand2 |> List.sortWith compareCards
        let compareCards card1 card2 = compareRanks card1.Rank card2.Rank
        List.compareWith compareCards sortedHand1 sortedHand2

let bestHands hands =
    hands
    |> List.sortWith compareHands
    |> List.rev
    |> List.groupBy (fun hand -> handRank hand)
    |> List.map (fun (_, hands) -> List.head hands)