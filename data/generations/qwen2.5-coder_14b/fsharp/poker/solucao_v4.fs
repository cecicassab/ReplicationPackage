module Poker

type Suit = Club | Diamond | Heart | Spade

type Rank =
    | Two = 2
    | Three = 3
    | Four = 4
    | Five = 5
    | Six = 6
    | Seven = 7
    | Eight = 8
    | Nine = 9
    | Ten = 10
    | Jack = 11
    | Queen = 12
    | King = 13
    | Ace = 14

type Card = { Suit: Suit; Rank: Rank }

type Hand = Card list

let parseCard (card: string) =
    let rank = match card.[0] with
               | '2' -> Rank.Two
               | '3' -> Rank.Three
               | '4' -> Rank.Four
               | '5' -> Rank.Five
               | '6' -> Rank.Six
               | '7' -> Rank.Seven
               | '8' -> Rank.Eight
               | '9' -> Rank.Nine
               | 'T' -> Rank.Ten
               | 'J' -> Rank.Jack
               | 'Q' -> Rank.Queen
               | 'K' -> Rank.King
               | 'A' -> Rank.Ace
               | _ -> failwith "Invalid rank"
    let suit = match card.[1] with
               | 'C' -> Suit.Club
               | 'D' -> Suit.Diamond
               | 'H' -> Suit.Heart
               | 'S' -> Suit.Spade
               | _ -> failwith "Invalid suit"
    { Suit = suit; Rank = rank }

let parseHand (hand: string) =
    hand.Split(' ') |> Array.map parseCard |> List.ofArray

let bestHands (hands: string list) =
    hands
    |> List.map parseHand
    |> List.sortByDescending (fun hand -> hand.Length) // Placeholder for actual hand ranking logic
    |> List.head