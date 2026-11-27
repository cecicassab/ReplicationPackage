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
      case determine_winner(board_list) do
        :none ->
          case count_marks(board_list) do
            {x_count, o_count} when x_count == o_count or x_count == o_count + 1 -> {:ok, :ongoing}
            _ -> {:error, "Invalid board"}
          end

        winner -> {:ok, :win}
      end
    end
  end

  defp invalid_board?(board_list) do
    Enum.any?(board_list, fn row -> String.length(row) != 9 or String.match?(row, ~r/[^XO ]/) end)
  end

  defp determine_winner(board_list) do
    lines = [
      Enum.slice(board_list, 0, 3),
      Enum.slice(board_list, 3, 3),
      Enum.slice(board_list, 6, 3),
      Enum.map(0..2, &Enum.at(&1, &2)),
      Enum.map(0..2, &Enum.at(Enum.at(board_list, &2), &1)),
      [Enum.at(Enum.at(board_list, 0), 0), Enum.at(Enum.at(board_list, 1), 1), Enum.at(Enum.at(board_list, 2), 2)],
      [Enum.at(Enum.at(board_list, 0), 2), Enum.at(Enum.at(board_list, 1), 1), Enum.at(Enum.at(board_list, 2), 0)]
    ]

    Enum.find_value(lines, :none, fn line ->
      case String.trim(line) do
        "" -> :none
        line when line == String.duplicate("X", 3) -> :x
        line when line == String.duplicate("O", 3) -> :o
        _ -> :none
      end
    end)
  end

  defp count_marks(board_list) do
    Enum.reduce(board_list, {0, 0}, fn row, {x_count, o_count} ->
      x_count = x_count + String.count(row, "X")
      o_count = o_count + String.count(row, "O")
      {x_count, o_count}
    end)
  end
end