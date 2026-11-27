defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board = String.split(board, "\n")
    board = Enum.map(board, fn row -> String.split(row, "|") |> Enum.map(&String.trim/1) end)

    case validate_board(board) do
      {:error, reason} -> {:error, reason}
      :ok ->
        case check_win(board) do
          :x -> {:ok, :win}
          :o -> {:ok, :win}
          false ->
            case Enum.all?(board, &Enum.all?(&1, &(&1 == ""))) do
              true -> {:ok, :draw}
              false -> {:ok, :ongoing}
            end
        end
    end
  end

  defp validate_board(board) do
    case board do
      [[_, _, _], [_, _, _], [_, _, _]] ->
        x_count = Enum.count(board |> List.flatten(), &(&1 == "X"))
        o_count = Enum.count(board |> List.flatten(), &(&1 == "O"))
        if x_count == o_count || x_count == o_count + 1 do
          :ok
        else
          {:error, "Invalid turn order"}
        end
      _ -> {:error, "Invalid board"}
    end
  end

  defp check_win(board) do
    # Check rows
    Enum.any?(board, fn row -> Enum.all?(row, &(&1 == "X")) || Enum.all?(row, &(&1 == "O")) end) ||
    # Check columns
    Enum.any?(0..2, fn col -> Enum.all?(board, fn row -> Enum.at(row, col) == "X" end) || Enum.all?(board, fn row -> Enum.at(row, col) == "O" end) end) ||
    # Check diagonals
    ((Enum.at(board, 0) |> Enum.at(0) == Enum.at(board, 1) |> Enum.at(1) && Enum.at(board, 1) |> Enum.at(1) == Enum.at(board, 2) |> Enum.at(2)) ||
      (Enum.at(board, 0) |> Enum.at(2) == Enum.at(board, 1) |> Enum.at(1) && Enum.at(board, 1) |> Enum.at(1) == Enum.at(board, 2) |> Enum.at(0)))
  end
end