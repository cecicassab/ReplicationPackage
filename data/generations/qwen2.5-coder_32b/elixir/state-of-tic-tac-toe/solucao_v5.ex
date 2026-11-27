defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    lines = String.split(board, "\n")
    grid = Enum.map(lines, &String.split(&1, " | "))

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
    rows = grid
    cols = Enum.zip_with(grid, & &1)
    diags = [
      [Enum.at(Enum.at(grid, 0), 0), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 2)],
      [Enum.at(Enum.at(grid, 0), 2), Enum.at(Enum.at(grid, 1), 1), Enum.at(Enum.at(grid, 2), 0)]
    ]

    Enum.any?(rows ++ cols ++ diags, &Enum.all?(&1, &(&1 == player)))
  end
end