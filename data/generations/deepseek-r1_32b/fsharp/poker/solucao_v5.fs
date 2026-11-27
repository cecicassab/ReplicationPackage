To solve this problem, we need to determine the best poker hand(s) from a given list of poker hands. Each hand consists of five cards, and the goal is to identify the hand(s) with the highest rank according to standard poker hand rankings.

### Approach
1. **Define Types**: We start by defining the types for suits, card values, and cards. This helps in clearly representing each component of the problem.
2. **Evaluate Hands**: For each hand, we evaluate its rank by checking for various poker hand combinations such as straight flush, four of a kind, full house, etc. Each hand is converted into a tuple that represents its strength, allowing for easy comparison.
3. **Determine the Best Hands**: After evaluating all hands, we find the maximum tuple representing the highest rank. We then collect all hands that have this maximum tuple.

### Solution Code
```fsharp
module Poker

type Suit = Clubs | Diamonds | Hearts | Spades

type Value = int

type Card = { Suit: Suit; Value: Value }

let isStraight (values: int list) : bool =
    let sorted = values |> List.sort
    if sorted = [2; 3; 4; 5; 14] then
        true
    else
        let max = List.max values
        let min = List.min values
        if max - min = 4 then
            let unique = values |> Set.ofList |> Set.count = 5
            unique
        else
            false

let evaluateHand (hand: Card list) : int list =
    let values = hand |> List.map (fun c -> c.Value) |> List.sortDescending
    let suits = hand |> List.map (fun c -> c.Suit)
    let isFlush = suits |> List.allEqual
    let isStraight = isStraight values
    let counts = values |> List.groupBy id |> List.map (fun (k, vs) -> (k, List.length vs)) |> Map.ofList

    if isStraight && isFlush then
        if List.head values = 14 then
            [8; 14]
        else
            [7; List.head values]
    else
        let four = counts |> Map.tryFindValue 4
        if four.IsSome then
            let quad = four.Value
            let kicker = values |> List.find (fun v -> v <> quad)
            [6; quad; kicker]
        else
            let three = counts |> Map.tryFindValue 3
            let pair = counts |> Map.tryFindValue 2
            if three.IsSome && pair.IsSome then
                [5; three.Value; pair.Value]
            else
                if isFlush then
                    [4] @ values
                else
                    if isStraight then
                        [3; List.head values]
                    else
                        if three.IsSome then
                            let trip = three.Value
                            let kickers = values |> List.filter (fun v -> v <> trip) |> List.sortDescending
                            [2; trip] @ kickers
                        else
                            let pairs = counts |> Map.filter (fun _ v -> v = 2) |> Map.toList
                            if pairs.Length >= 2 then
                                let pairValues = pairs |> List.map fst |> List.sortDescending
                                let highPair = pairValues.[0]
                                let lowPair = pairValues.[1]
                                let kicker = values |> List.find (fun v -> v <> highPair && v <> lowPair)
                                [1; highPair; low