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
      if winner?(grid, "X") do
        {:ok, :win}
      elsif winner?(grid, "O") do
        {:ok, :win}
      else
        {:ok, :draw}
      end
    else
      {:ok, :ongoing}
    end
  end

  defp valid_turn_order(grid) do
    x_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "X" end) end)
    o_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "O" end) end)
    x_count >= o_count and (x_count == o_count or winner?(grid, "X"))
  end

  defp game_over?(grid) do
    winner?(grid, "X") or winner?(grid, "O") or Enum.all?(grid, fn row -> Enum.any?(row, fn cell -> cell == " " end) end)
  end

  defp winner?(grid, mark) do
    winning_lines = [
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, i), 0) end),
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, i), 1) end),
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, i), 2) end),
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, 0), i) end),
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, 1), i) end),
      Enum.map(0..2, fn i -> Enum.at(Enum.at(grid, 2), i) end),
      [Enum.at(Enum.at(grid, 0), 0), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 2)],
      [Enum.at(Enum.at(grid, 0), 2), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 0)]
    ]

    Enum.any?(winning_lines, fn line -> Enum.all?(line, fn cell -> cell == mark end) end)
  end
end