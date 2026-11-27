defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    lines = String.split(board, "\n")
    grid = Enum.map(lines, fn line -> String.split(line, " | ") end)

    flat_grid = List.flatten(grid)
    x_count = Enum.count(flat_grid, "X")
    o_count = Enum.count(flat_grid, "O")

    cond do
      x_count - o_count > 1 or x_count < o_count ->
        {:error, "Invalid turn order"}
      has_winner?(grid, "X") and has_winner?(grid, "O") ->
        {:error, "Game continued after win"}
      has_winner?(grid, "X") ->
        {:ok, :win}
      has_winner?(grid, "O") ->
        {:error, "Game continued after win"}
      Enum.any?(flat_grid, &(&1 == " ")) ->
        {:ok, :ongoing}
      true ->
        {:ok, :draw}
    end
  end

  defp has_winner?(grid, player) do
    Enum.any?(winning_lines(), fn line ->
      Enum.all?(line, fn {row, col} -> Enum.at(Enum.at(grid, row), col) == player end)
    end)
  end

  defp winning_lines() do
    [
      [{0, 0}, {0, 1}, {0, 2}], # Top row
      [{1, 0}, {1, 1}, {1, 2}], # Middle row
      [{2, 0}, {2, 1}, {2, 2}], # Bottom row
      [{0, 0}, {1, 0}, {2, 0}], # Left column
      [{0, 1}, {1, 1}, {2, 1}], # Middle column
      [{0, 2}, {1, 2}, {2, 2}], # Right column
      [{0, 0}, {1, 1}, {2, 2}], # Diagonal from top-left to bottom-right
      [{0, 2}, {1, 1}, {2, 0}]  # Diagonal from top-right to bottom-left
    ]
  end
end