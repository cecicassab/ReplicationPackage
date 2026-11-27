### User:
You are a Software Engineer specialized in FSHARP. You rigorously adopt the Functional paradigm.

Solve the following programming challenge:

--- INSTRUCTIONS ---
# Instructions

Pick the best hand(s) from a list of poker hands.

See [Wikipedia][poker-hands] for an overview of poker hands.

[poker-hands]: https://en.wikipedia.org/wiki/List_of_poker_hands

# Instructions append

## Hints

- [Designing with types](http://fsharpforfunandprofit.com/series/designing-with-types.html) To come up with a clean and easy to read solution for this make sure to choose the right types to represent the different parts of the problem (think of suits, values, cards, etc)

--- END OF INSTRUCTIONS ---

--- STARTER CODE / REQUIRED SIGNATURE ---
module Poker

// TODO: implement this module
--- END OF STARTER CODE ---

CRITICAL: You MUST keep the exact function/class/method names and parameters from the starter code above.

Strict rules for your answer:
1. Return ONLY the implementation code inside ```fsharp ... ```.
2. Do NOT change function/class signatures specified in the starter code.
3. Don't write any explanation, introduction, or text outside the block of code.



### Response:
module Poker

type Card = {
    Suit: string
    Value: string
}

type PokerHand = {
    Cards: Card list
}

let pickBestHands (hands: PokerHand list) =
    hands
    |> List.map (fun hand -> hand.Cards)
    |> List.map (fun cards -> // TODO: implement logic to determine best hand from cards)
    |> List.filter (fun hand -> // TODO: implement logic to filter out any hands that are not the best)
    |> List.map (fun hand -> // TODO: implement logic to return best hand(s) as PokerHand list)