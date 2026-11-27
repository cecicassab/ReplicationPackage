To solve this problem, we need to determine the best poker hand(s) from a given list of poker hands. Each hand is evaluated based on standard poker hand rankings, and the goal is to identify the hand(s) with the highest rank.

### Approach
1. **Define Types**: We start by defining the necessary types to represent suits, cards, and hands. A `Suit` is an enumeration of the four possible suits. A `Card` is a record containing a suit and a value. A `Hand` is a list of five cards.

2. **Helper Functions**:
   - **isStraight**: Checks if the values of the cards form a straight (five consecutive values). It also handles the special case where Ace can be low (e.g., A-2-3-4-5).
   - **countValues**: Counts the occurrences of each card value and returns a list of tuples sorted by count and value in descending order.

3. **Evaluate Hand**: This function evaluates the rank of a given hand by checking for various poker hand rankings such as straight flush, four of a kind, full house, etc. It returns a tuple representing the rank and tie-breakers.

4. **Determine Best Hands**: This function evaluates each hand, finds the maximum rank, and collects all hands that have this maximum rank.

### Solution Code
```fsharp
module Poker

type Suit = 
    | Clubs
    | Diamonds
    | Hearts
    | Spades

type Card = { Suit: Suit; Value: int }

type Hand = Card list

let isStraight (values: int list) : int option =
    let sorted = List.sort values
    let isConsecutive = 
        List.fold (fun acc (i, next) -> acc && (next = i + 1)) true (List.zip sorted (List.tail sorted))
    if isConsecutive then
        Some (List.last sorted)
    else
        if sorted = [2;3;4;5;14] then
            Some 5
        else
            None

let countValues (values: int list) : (int * int) list =
    let counts = 
        values 
        |> List.groupBy id 
        |> List.map (fun (k, vs) -> (List.length vs, k))