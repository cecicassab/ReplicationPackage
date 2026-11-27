defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    lines = String.split(board, "\n")
    if length(lines) != 3 or Enum.any?(lines, fn line -> String.length(line) != 9 end) do
      {:error, "Invalid board format"}
    end

    grid = Enum.map(lines, fn line -> String.graphemes(line) end)

    if not valid_turn_order(grid) do
      {:error, "Invalid turn order"}
    end

    if game_over?(grid) do
      {:ok, :win}
    elsif ongoing?(grid) do
      {:ok, :ongoing}
    else
      {:ok, :draw}
    end
  end

  defp valid_turn_order(grid) do
    x_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "X" end) end)
    o_count = Enum.count(grid, fn row -> Enum.count(row, fn cell -> cell == "O" end) end)
    x_count >= o_count and (x_count == o_count or Enum.any?(grid, fn row -> Enum.any?(row, fn cell -> cell == "X" end) end))
  end

  defp game_over?(grid) do
    winning_lines = [
      Enum.join(Enum.at(grid, 0), ""),
      Enum.join(Enum.at(grid, 1), ""),
      Enum.join(Enum.at(grid, 2), ""),
      Enum.join(Enum.map(grid, fn row -> Enum.at(row, 0) end), ""),
      Enum.join(Enum.map(grid, fn row -> Enum.at(row, 1) end), ""),
      Enum.join(Enum.map(grid, fn row -> Enum.at(row, 2) end), ""),
      Enum.join(Enum.map(grid, fn {row, col} -> Enum.at(Enum.at(grid, row), col) end) |> Enum.with_index(0), ""),
      Enum.join(Enum.map(grid, fn {row, col} -> Enum.at(Enum.at(grid, row), Enum.at(Enum.reverse(grid), col)) end) |> Enum.with_index(0), "")
    ]

    Enum.any?(winning_lines, fn line -> String.length(line) == 3 and String.duplicate(Enum.at(line, 0), 3) == line end)
  end

  defp ongoing?(grid) do
    Enum.any?(grid, fn row -> Enum.any?(row, fn cell -> cell == " " end) end)
  end
end