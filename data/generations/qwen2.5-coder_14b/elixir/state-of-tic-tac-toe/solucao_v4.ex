defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board_list = String.split(board, "\n")
    |> Enum.map(&String.split(&1, " | "))

    if invalid_board?(board_list) do
      {:error, "Invalid board"}
    else
      case check_winner(board_list) do
        nil -> 
          if Enum.all?(board_list, fn row -> Enum.all?(row, &(&1 != " ")) end) do
            {:ok, :draw}
          else
            {:ok, :ongoing}
          end
        winner -> {:ok, :win}
      end
    end
  end

  defp invalid_board?(board) do
    count = fn mark -> Enum.count(Enum.join(board), mark) end
    x_count = count.("X")
    o_count = count.("O")

    x_count < o_count or x_count > o_count + 1
  end

  defp check_winner(board) do
    lines = board ++ Enum.map(0..2, &Enum.at(&1, board)) ++ [Enum.map(0..2, &Enum.at(board, &1))]

    Enum.find(lines, nil, fn line -> 
      line == ["X", "X", "X"] or line == ["O", "O", "O"]
    end)
  end
end