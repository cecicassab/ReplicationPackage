defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    rows = String.split(board, "\n")
    if length(rows) != 3 or Enum.any?(rows, fn row -> String.length(row) != 9 end) do
      {:error, "Invalid board format"}
    end

    grid = Enum.map(rows, fn row -> String.graphemes(row) end)

    if not valid_turn_order(grid) do
      {:error, "Invalid turn order"}
    end

    if game_over?(grid) do
      {:ok, :win}
    else
      {:ok, :ongoing}
    end
  end

  defp valid_turn_order(grid) do
    x_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "X" end) end)
    o_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "O" end) end)
    x_count == o_count or x_count == o_count + 1
  end

  defp game_over?(grid) do
    winning_combinations = [
      # Rows
      grid |> Enum.at(0),
      grid |> Enum.at(1),
      grid |> Enum.at(2),
      # Columns
      Enum.map(grid, fn row -> Enum.at(row, 0) end),
      Enum.map(grid, fn row -> Enum.at(row, 1) end),
      Enum.map(grid, fn row -> Enum.at(row, 2) end),
      # Diagonals
      [Enum.at(Enum.at(grid, 0), 0), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 2)],
      [Enum.at(Enum.at(grid, 0), 2), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 0)]
    ]

    Enum.any?(winning_combinations, fn combination -> Enum.all?(combination, fn cell -> cell == "X" end) end) or
      Enum.any?(winning_combinations, fn combination -> Enum.all?(combination, fn cell -> cell == "O" end) end) or
      Enum.all?(grid, fn row -> Enum.all?(row, fn cell -> cell != " " end) end)
  end
end