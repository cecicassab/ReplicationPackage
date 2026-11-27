defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board = String.split(board, "\n")
    board = Enum.map(board, fn row -> String.split(row, "|") |> Enum.map(&String.trim/1) end)

    case validate_board(board) do
      {:ok, _} ->
        case check_win(board) do
          :x -> {:ok, :win}
          :o -> {:ok, :win}
          false ->
            case check_draw(board) do
              true -> {:ok, :draw}
              false -> {:ok, :ongoing}
            end
        end
      {:error, reason} -> {:error, reason}
    end
  end

  defp validate_board(board) do
    case Enum.count(board) do
      3 ->
        Enum.all?(board, fn row -> Enum.count(row) == 3 end) ||
          {:error, "Invalid board size"}
      _ -> {:error, "Invalid board size"}
    end
  end

  defp check_win(board) do
    check_rows(board) || check_cols(board) || check_diagonals(board)
  end

  defp check_rows(board) do
    Enum.any?(board, fn row -> Enum.all?(row, &(&1 == "X")) || Enum.all?(row, &(&1 == "O")) end)
  end

  defp check_cols(board) do
    Enum.any?(0..2, fn col ->
      Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "X" end) ||
        Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "O" end)
    end)
  end

  defp check_diagonals(board) do
    (Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "X" end) ||
       Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "O" end)) &&
      (Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2 - i) == "X" end) ||
       Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2 - i) == "O" end))
  end

  defp check_draw(board) do
    Enum.all?(board, fn row -> Enum.all?(row, &(&1 != "")) end)
  end
end