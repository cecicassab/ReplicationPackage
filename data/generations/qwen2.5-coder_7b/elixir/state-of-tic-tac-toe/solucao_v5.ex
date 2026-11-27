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

    board_matrix = Enum.map(rows, fn row -> String.graphemes(row) end)

    if not valid_turn_order(board_matrix) do
      {:error, "Invalid turn order"}
    end

    if game_over?(board_matrix) do
      {:ok, :win}
    elsif not ongoing?(board_matrix) do
      {:ok, :draw}
    else
      {:ok, :ongoing}
    end
  end

  defp valid_turn_order(board) do
    x_count = Enum.count(board, fn row -> Enum.count(row, fn cell -> cell == "X" end) end)
    o_count = Enum.count(board, fn row -> Enum.count(row, fn cell -> cell == "O" end) end)
    x_count == o_count or x_count == o_count + 1
  end

  defp game_over?(board) do
    winning_combinations = [
      # Rows
      board,
      Enum.map(board, fn row -> Enum.at(row, 0) end),
      Enum.map(board, fn row -> Enum.at(row, 1) end),
      Enum.map(board, fn row -> Enum.at(row, 2) end),
      # Columns
      Enum.map(board, fn row -> Enum.at(row, 0) end),
      Enum.map(board, fn row -> Enum.at(row, 1) end),
      Enum.map(board, fn row -> Enum.at(row, 2) end),
      # Diagonals
      Enum.map(board, fn row -> Enum.at(row, Enum.indexOf(row, "X")) end),
      Enum.map(board, fn row -> Enum.at(row, Enum.indexOf(row, "O")) end)
    ]

    Enum.any?(winning_combinations, fn combination -> combination == ["X", "X", "X"] end) or
      Enum.any?(winning_combinations, fn combination -> combination == ["O", "O", "O"] end)
  end

  defp ongoing?(board) do
    Enum.any?(board, fn row -> Enum.any?(row, fn cell -> cell == " " end) end)
  end
end