To solve this problem, we need to determine the state of a tic-tac-toe game given a 3x3 board. The possible states are a win for either player, a draw, or the game still being ongoing. Additionally, we need to validate the board configuration to ensure it follows the rules of tic-tac-toe.

### Approach
1. **Validation of Board Configuration**: 
   - Ensure the counts of 'X' and 'O' are valid. 'X' can either be equal to 'O' or exactly one more than 'O' since 'X' always starts first.
   - Check that both players cannot have winning lines simultaneously.
   - Ensure that if 'X' has a winning line, 'X' count is exactly one more than 'O'.
   - Ensure that if 'O' has a winning line, 'O' count is equal to 'X'.

2. **Determine the Game State**:
   - If either player has a winning line, the state is a win.
   - If the board is full and no player has a winning line, the state is a draw.
   - If neither of the above conditions is met, the game is still ongoing.

### Solution Code
```clojure
(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (letfn [(winning? [player]
            (let [winning-rows (some (fn [row] (every? #(= % player) row)) board)
                  winning-cols (some (fn [col] (every? #(= % player) (map (fn [row] (row col)) board))) (range 3))
                  winning-diag1 (every? #(= % player) (map (fn [i] (board i i)) (range 3)))
                  winning-diag2 (every? #(= % player) (map (fn [i] (board i (- 2 i))) (range 3)))]
              (or winning-rows winning-cols winning-diag1 winning-di