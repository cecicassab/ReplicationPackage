defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board
    |> Enum.map(&String.graphemes/1)
    |> check_rows()
    |> check_columns()
    |> check_diagonals()
  end

  defp check_rows(board) do
    board
    |> Enum.map(&check_row/1)
    |> Enum.find(&(&1 != :none))
  end

  defp check_row(row) do
    row
    |> Enum.chunk_every(2)
    |> Enum.map(&Enum.join/1)
    |> Enum.find(&(&1 == "XX" || &1 == "OO"))
  end

  defp check_columns(board) do
    board
    |> Enum.chunk_every(2)
    |> Enum.map(&Enum.join/1)
    |> check_rows()
  end

  defp check_diagonals(board) do
    board
    |> check_diagonal_left_right()
    |> check_diagonal_right_left()
  end

  defp check_diagonal_left_right(board) do
    board
    |> Enum.chunk_every(2)
    |> Enum.map(&Enum.join/1)
    |> check_row()
  end

  defp check_diagonal_right_left(board) do
    board
    |> Enum.chunk_every(2)
    |> Enum.reverse()
    |> Enum.map(&Enum.join/1)
    |> check_row()
  end
end