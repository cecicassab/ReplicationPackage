defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board_list = String.split(board, "\n", trim: true)

    if invalid_board?(board_list) do
      {:error, "Invalid board"}
    else
      case check_winner(board_list) do
        nil -> check_draw(board_list)
        winner -> {:ok, :win}
      end
    end
  end

  defp invalid_board?(board_list) do
    count_x = Enum.count(board_list, fn row -> String.count(row, "X") end)
    count_o = Enum.count(board_list, fn row -> String.count(row, "O") end)

    count_x < count_o or count_x > count_o + 1
  end

  defp check_winner(board_list) do
    lines = [
      Enum.slice(board_list, 0, 3),  # Rows
      Enum.slice(board_list, 3, 3),
      Enum.slice(board_list, 6, 3),
      Enum.map(0..2, fn i -> Enum.at(board_list, i) |> String.at(i) end),  # Columns
      Enum.map(0..2, fn i -> Enum.at(board_list, i) |> String.at(2 - i) end),  # Diagonals
      Enum.map(0..2, fn i -> Enum.at(board_list, i) |> String.at(0) end),
      Enum.map(0..2, fn i -> Enum.at(board_list, i) |> String.at(2) end)
    ]

    Enum.find(lines, fn line ->
      line == String.duplicate("X", 3) or line == String.duplicate("O", 3)
    end)
  end

  defp check_draw(board_list) do
    if Enum.any?(board_list, fn row -> String.contains?(row, " ") end) do
      {:ok, :ongoing}
    else
      {:ok, :draw}
    end
  end
end