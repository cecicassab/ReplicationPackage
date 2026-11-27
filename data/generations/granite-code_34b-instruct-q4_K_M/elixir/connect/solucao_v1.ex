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
    |> case do
      :none -> :none
      _ -> :X
    end
  end

  defp check_rows(board) do
    board
    |> Enum.map(&check_line/1)
    |> Enum.reduce(:none, fn
      :none, acc -> acc
      acc, :none -> acc
      :X, :X -> :X
      :O, :O -> :O
    end)
  end

  defp check_columns(board) do
    board
    |> Enum.zip()
    |> Enum.map(&check_line/1)
    |> Enum.reduce(:none, fn
      :none, acc -> acc
      acc, :none -> acc
      :X, :X -> :X
      :O, :O -> :O
    end)
  end

  defp check_diagonals(board) do
    board
    |> check_diagonal_left_right()
    |> check_diagonal_right_left()
    |> case do
      :none -> :none
      _ -> :X
    end
  end

  defp check_diagonal_left_right(board) do
    board
    |> Enum.with_index()
    |> Enum.map(fn {row, i} -> Enum.at(row, i) end)
    |> check_line()
  end

  defp check_diagonal_right_left(board) do
    board
    |> Enum.with_index()
    |> Enum.map(fn {row, i} -> Enum.at(row, length(row) - 1 - i) end)
    |> check_line()
  end

  defp check_line(line) do
    line
    |> Enum.reduce(:none, fn
      :none, acc -> acc
      acc, :none -> acc
      :X, :X -> :X
      :O, :O -> :O
    end)
  end
end