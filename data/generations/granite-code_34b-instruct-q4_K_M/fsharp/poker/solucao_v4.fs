module Poker

type Card = {
    Suit: string
    Value: string
}

type PokerHands =
    | HighCard of Card
    | OnePair of Card * Card
    | TwoPair of Card * Card * Card
    | ThreeOfAKind of Card * Card * Card
    | Straight of Card * Card * Card * Card * Card
    | Flush of Card * Card * Card * Card * Card
    | FullHouse of Card * Card * Card * Card
    | FourOfAKind of Card * Card * Card * Card
    | StraightFlush of Card * Card * Card * Card * Card

let pickBestHands (hand1: PokerHands) (hand2: PokerHands) =
    match hand1, hand2 with
    | HighCard _, HighCard _ -> failwith "Cannot compare high cards"
    | OnePair _, OnePair _ -> failwith "Cannot compare one pair"
    | TwoPair _, TwoPair _ -> failwith "Cannot compare two pair"
    | ThreeOfAKind _, ThreeOfAKind _ -> failwith "Cannot compare three of a kind"
    | Straight _, Straight _ -> failwith "Cannot compare straight"
    | Flush _, Flush _ -> failwith "Cannot compare flush"
    | FullHouse _, FullHouse _ -> failwith "Cannot compare full house"
    | FourOfAKind _, FourOfAKind _ -> failwith "Cannot compare four of a kind"
    | StraightFlush _, StraightFlush _ -> failwith "Cannot compare straight flush"
    | _ -> failwith "Invalid poker hands"