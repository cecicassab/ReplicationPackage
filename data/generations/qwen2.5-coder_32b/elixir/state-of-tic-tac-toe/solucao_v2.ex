defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    lines = String.split(board, "\n")
    grid = Enum.map(lines, fn line -> String.split(line, " | ") end)
    flat_grid = List.flatten(grid)

    with :ok <- validate_board(flat_grid),
         {:ok, x_count, o_count} <- count_marks(flat_grid),
         :ok <- validate_turn_order(x_count, o_count),
         :ok <- validate_game_end(flat_grid, x_count, o_count) do
      determine_state(flat_grid, x_count, o_count)
    end
  end

  defp validate_board(flat_grid) do
    if length(flat_grid) == 9 and Enum.all?(flat_grid, &(&1 in [" ", "X", "O"])) do
      :ok
    else
      {:error, "Invalid board format"}
    end
  end

  defp count_marks(flat_grid) do
    x_count = Enum.count(flat_grid, &(&1 == "X"))
    o_count = Enum.count(flat_grid, &(&1 == "O"))
    {:ok, x_count, o_count}
  end

  defp validate_turn_order(x_count, o_count) do
    if x_count == o_count or x_count == o_count + 1 do
      :ok
    else
      {:error, "Invalid turn order"}
    end
  end

  defp validate_game_end(flat_grid, x_count, o_count) do
    if has_winner?(flat_grid, "X") and x_count <= o_count do
      {:error, "Game continued after X won"}
    else if has_winner?(flat_grid, "O") and x_count > o_count do
      {:error, "Game continued after O won"}
    else
      :ok
    end
  end

  defp determine_state(flat_grid, x_count, o_count) do
    cond do
      has_winner?(flat_grid, "X") -> {:ok, :win}
      has_winner?(flat_grid, "O") -> {:ok, :win}
      Enum.any?(flat_grid, &(&1 == " ")) -> {:ok, :ongoing}
      true -> {:ok, :draw}
    end
  end

  defp has_winner?(flat_grid, mark) do
    winning_lines = [
      [0, 1, 2], [3, 4, 5], [6, 7, 8], # Rows
      [0, 3, 6], [1, 4, 7], [2, 5, 8], # Columns
      [0, 4, 8], [2, 4, 6]            # Diagonals
    ]

    Enum.any?(winning_lines, fn line ->
      Enum.all?(line, fn index -> Enum.at(flat_grid, index) == mark end)
    end)
  end
end