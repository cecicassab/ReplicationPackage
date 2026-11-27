To solve this problem, we need to determine the state of a tic-tac-toe game given a board configuration. The possible states are a win for either player, a draw, or an ongoing game. Additionally, we need to validate the board configuration to ensure it adheres to the rules of tic-tac-toe.

### Approach
1. **Parse the Board**: Convert the input string into a structured format (rows and columns) to facilitate easier validation and state determination.
2. **Validate Cells**: Ensure each cell contains only valid characters ("X", "O", or empty).
3. **Count Pieces**: Count the number of "X" and "O" pieces to ensure they follow the rules (X can be equal to or one more than O).
4. **Check Winning Conditions**: Determine if either player has a winning line (row, column, or diagonal).
5. **Validate Game Continuation**: Ensure the game did not continue after a win, which would make the board invalid.
6. **Determine Game State**: Based on the counts and winning conditions, determine if the game is a win, draw, or ongoing.

### Solution Code
```elixir
defmodule StateOfTicTacToe do
  @doc """
  Determine the state of a tic-tac-toe game given a board configuration.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    lines = String.split(board, "\n")
    rows = []

    for line <- lines do
      line = String.trim(line)
      if String.starts_with?(line, "___") do
        nil
      else
        cells = String.split(line, "|")
        if length(cells) != 3 do
          return {:error, "Invalid row"}
        end
        cells = Enum.map(cells, &String.trim/1)
        invalid = Enum.any?(cells, fn cell -> cell not in ["", "X", "O"] end)
        if invalid do
          return {:error, "Invalid cell