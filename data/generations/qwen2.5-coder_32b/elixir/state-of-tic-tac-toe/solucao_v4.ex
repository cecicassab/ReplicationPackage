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
      x_count - o_count > 1 or o_count > x_count ->
        {:error, "Invalid board: wrong turn order"}

      won?("X", grid) and won?("O", grid) ->
        {:error, "Invalid board: continued playing after win"}

      won?("X", grid) ->
        {:ok, :win}

      won?("O", grid) ->
        {:error, "Invalid board: continued playing after win"}

      Enum.any?(flat_grid, &(&1 == " ")) ->
        {:ok, :ongoing}

      true ->
        {:ok, :draw}
    end
  end

  defp won?(player, grid) do
    rows = grid
    columns = Enum.zip_with(rows, &List.to_tuple/1)
    diagonals = [
      [Enum.at(Enum.at(grid, 0), 0), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 2)],
      [Enum.at(Enum.at(grid, 0), 2), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 0)]
    ]

    Enum.any?(rows ++ columns ++ diagonals, fn line -> Enum.all?(line, &(&1 == player)) end)
  end
end