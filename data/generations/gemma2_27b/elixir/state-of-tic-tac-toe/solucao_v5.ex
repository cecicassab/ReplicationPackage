defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board = String.split(board, "\n")
    board = Enum.map(board, fn row -> String.split(row, "|") |> Enum.reject(&(&1 == "")) end)
    
    case validate_board(board) do
      {:ok, board} ->
        case check_win(board) do
          {:ok, winner} -> {:ok, :win}
          :no_win ->
            case Enum.all?(board, &Enum.all?(&1, &(&1 == "X" || &1 == "O"))) do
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
        case Enum.all?(board, &Enum.count(&1) == 3) do
          true ->
            x_count = Enum.count(List.flatten(board), &(&1 == "X"))
            o_count = Enum.count(List.flatten(board), &(&1 == "O"))
            case {x_count, o_count} do
              {x, o} when x == o || x == o + 1 -> {:ok, board}
              _ -> {:error, "Invalid board: Incorrect number of X and O"}
            end
          false -> {:error, "Invalid board: Incorrect number of rows"}
        end
      _ -> {:error, "Invalid board: Incorrect number of rows"}
    end
  end

  defp check_win(board) do
    # Check rows
    for row <- board do
      if Enum.all?(row, &(&1 == "X")) do
        return {:ok, "X"}
      end
      if Enum.all?(row, &(&1 == "O")) do
        return {:ok, "O"}
      end
    end

    # Check columns
    for col <- 0..2 do
      if Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "X" end) do
        return {:ok, "X"}
      end
      if Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "O" end) do
        return {:ok, "O"}
      end
    end

    # Check diagonals
    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "X" end) do
      return {:ok, "X"}
    end
    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2-i) == "X" end) do
      return {:ok, "X"}
    end
    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "O" end) do
      return {:ok, "O"}
    end
    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2-i) == "O" end) do
      return {:ok, "O"}
    end

    :no_win
  end
end