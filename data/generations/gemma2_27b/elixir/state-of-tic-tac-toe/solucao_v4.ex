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
            case Enum.count(List.flatten(board, :into)) do
              9 -> {:ok, :draw}
              _ -> {:ok, :ongoing}
            end
        end
      {:error, reason} -> {:error, reason}
    end
  end

  defp validate_board(board) do
    # Check board dimensions
    unless Enum.all?(board, &(&1 |> length == 3)) do
      {:error, "Invalid board dimensions"}
    end

    # Check for valid symbols
    unless Enum.all?(List.flatten(board), &(&1 in ["X", "O", ""])) do
      {:error, "Invalid symbols on the board"}
    end

    # Check turn order
    x_count = Enum.count(List.flatten(board), &(&1 == "X"))
    o_count = Enum.count(List.flatten(board), &(&1 == "O"))
    unless x_count == o_count || x_count == o_count + 1 do
      {:error, "Invalid turn order"}
    end

    {:ok, board}
  end

  defp check_win(board) do
    # Check rows
    Enum.any?(board, fn row -> Enum.all?(row, &(&1 == "X")) || Enum.all?(row, &(&1 == "O")) end) ||
    # Check columns
    Enum.any?(0..2, fn col -> Enum.all?(board, fn row -> row |> Enum.at(col) == "X" end) || Enum.all?(board, fn row -> row |> Enum.at(col) == "O" end) end) ||
    # Check diagonals
    ((Enum.at(board, 0) |> Enum.at(0) == Enum.at(board, 1) |> Enum.at(1) && Enum.at(board, 1) |> Enum.at(1) == Enum.at(board, 2) |> Enum.at(2)) ||
     (Enum.at(board, 0) |> Enum.at(2) == Enum.at(board, 1) |> Enum.at(1) && Enum.at(board, 1) |> Enum.at(1) == Enum.at(board, 2) |> Enum.at(0)))
  end
end