defmodule StateOfTicTacToe do
  @doc """
  Determine the state a game of tic-tac-toe where X starts.
  """
  @spec game_state(board :: String.t()) :: {:ok, :win | :ongoing | :draw} | {:error, String.t()}
  def game_state(board) do
    board = String.split(board, "\n") |> Enum.map(&String.trim/1)
    case validate_board(board) do
      {:ok, board} ->
        case check_win(board) do
          {:ok, winner} -> {:ok, :win}
          :no_win ->
            case Enum.count(board |> List.flatten(), &(&1 == " ")) do
              0 -> {:ok, :draw}
              _ -> {:ok, :ongoing}
            end
        end
      {:error, reason} -> {:error, reason}
    end
  end

  defp validate_board(board) do
    unless Enum.count(board) == 3 do
      {:error, "Invalid board size"}
    end

    board = Enum.map(board, fn row ->
      unless String.length(row) == 3 do
        {:error, "Invalid row size"}
      end
      String.graphemes(row)
    end)

    unless Enum.all?(board, fn row -> Enum.all?(row, &(&1 in ["X", "O", " "] )) end) do
      {:error, "Invalid characters on the board"}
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
    for row <- board do
      if Enum.all?(row, &(&1 == "X")) do
        {:ok, "X"}
      elsif Enum.all?(row, &(&1 == "O")) do
        {:ok, "O"}
      end
    end

    # Check columns
    for col <- 0..2 do
      if Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "X" end) do
        {:ok, "X"}
      elsif Enum.all?(0..2, fn row -> board |> Enum.at(row) |> Enum.at(col) == "O" end) do
        {:ok, "O"}
      end
    end

    # Check diagonals
    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "X" end) do
      {:ok, "X"}
    elsif Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(i) == "O" end) do
      {:ok, "O"}
    end

    if Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2-i) == "X" end) do
      {:ok, "X"}
    elsif Enum.all?(0..2, fn i -> board |> Enum.at(i) |> Enum.at(2-i) == "O" end) do
      {:ok, "O"}
    end

    :no_win
  end
end