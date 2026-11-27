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

    grid = Enum.map(rows, fn row -> String.to_charlist(row) end)
    x_count = Enum.count(grid, fn row -> Enum.count(row, ?X) end)
    o_count = Enum.count(grid, fn row -> Enum.count(row, ?O) end)

    if x_count < o_count or x_count - o_count > 1 do
      {:error, "Invalid turn order"}
    end

    if check_winner(grid, ?X) do
      {:ok, :win}
    elsif check_winner(grid, ?O) do
      {:ok, :win}
    elsif x_count + o_count == 9 do
      {:ok, :draw}
    else
      {:ok, :ongoing}
    end
  end

  defp check_winner(grid, mark) do
    winning_combinations = [
      # Rows
      [[0, 0], [0, 1], [0, 2]],
      [[1, 0], [1, 1], [1, 2]],
      [[2, 0], [2, 1], [2, 2]],
      # Columns
      [[0, 0], [1, 0], [2, 0]],
      [[0, 1], [1, 1], [2, 1]],
      [[0, 2], [1, 2], [2, 2]],
      # Diagonals
      [[0, 0], [1, 1], [2, 2]],
      [[0, 2], [1, 1], [2, 0]]
    ]

    Enum.any?(winning_combinations, fn combination ->
      Enum.all?(combination, fn {row, col} -> Enum.at(Enum.at(grid, row), col) == mark end)
    end)
  end
end