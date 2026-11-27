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
        :win -> {:ok, :win}
        :draw -> {:ok, :draw}
        _ -> {:ok, :ongoing}
      end
    end
  end

  defp invalid_board?(board_list) do
    count_x = Enum.count(board_list, fn row -> String.count(row, "X") end)
    count_o = Enum.count(board_list, fn row -> String.count(row, "O") end)

    count_x < count_o or count_x - count_o > 1
  end

  defp check_winner(board_list) do
    lines = [
      Enum.slice(board_list, 0, 3),  # Rows
      Enum.slice(board_list, 3, 3),
      Enum.slice(board_list, 6, 3),
      Enum.map(0..2, &Enum.at(&1, &2)),  # Columns
      Enum.map(0..2, &Enum.at(Enum.at(board_list, &1), &2)),  # Diagonals
      Enum.map(0..2, &Enum.at(Enum.at(board_list, 2 - &1), &2))
    ]

    if Enum.any?(lines, &has_three_of_a_kind?(&1, "X")) do
      :win
    else
      if Enum.any?(lines, &has_three_of_a_kind?(&1, "O")) do
        :win
      else
        if Enum.all?(board_list, &String.match?(&1, ~r/^[XO ]{3}$/)) do
          :draw
        else
          :ongoing
        end
      end
    end
  end

  defp has_three_of_a_kind?(line, mark) do
    String.match?(Enum.join(line), ~r/^#{mark}{3}$/)
  end
end