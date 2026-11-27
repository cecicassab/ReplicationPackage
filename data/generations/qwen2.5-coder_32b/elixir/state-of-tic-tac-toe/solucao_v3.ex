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
      x_count - o_count != 1 and x_count != o_count -> {:error, "Invalid turn order"}
      x_count < o_count -> {:error, "Invalid turn order"}
      true ->
        case check_winner(grid) do
          :x -> {:ok, :win}
          :o -> {:ok, :win}
          :none when Enum.any?(flat_grid, &(&1 == " ")) -> {:ok, :ongoing}
          :none -> {:ok, :draw}
        end
    end
  end

  defp check_winner(grid) do
    rows = grid
    cols = Enum.zip_with(grid, & &1)
    diags = [
      [Enum.at(Enum.at(grid, 0), 0), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 2)],
      [Enum.at(Enum.at(grid, 0), 2), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 0)]
    ]

    all_lines = rows ++ cols ++ diags

    cond do
      Enum.any?(all_lines, &(&1 == ["X", "X", "X"])) -> :x
      Enum.any?(all_lines, &(&1 == ["O", "O", "O"])) -> :o
      true -> :none
    end
  end
end