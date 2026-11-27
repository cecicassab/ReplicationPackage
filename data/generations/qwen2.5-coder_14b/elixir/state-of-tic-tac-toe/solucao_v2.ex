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
      case determine_state(board_list) do
        :win -> {:ok, :win}
        :draw -> {:ok, :draw}
        _ -> {:ok, :ongoing}
      end
    end
  end

  defp invalid_board?(board_list) do
    count = fn char -> Enum.count(board_list, &String.contains?(&1, char)) end
    x_count = count.("X")
    o_count = count.("O")

    x_count < o_count or x_count - o_count > 1
  end

  defp determine_state(board_list) do
    lines = board_list ++ Enum.map(0..2, &Enum.at(&1, board_list))

    if Enum.any?(lines, &winning_line?(&1, "X")) do
      :win
    else
      if Enum.any?(lines, &winning_line?(&1, "O")) do
        :win
      else
        if Enum.all?(board_list, &String.contains?(&1, "XO")) do
          :draw
        else
          :ongoing
        end
      end
    end
  end

  defp winning_line?(line, player) do
    String.duplicate(player, 3) == String.replace(line, " ", "")
  end
end