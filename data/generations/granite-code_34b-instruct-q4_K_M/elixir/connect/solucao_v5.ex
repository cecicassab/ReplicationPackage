defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board
    |> Enum.map(&String.graphemes/1)
    |> check_rows()
    |> check_cols()
    |> check_diagonals()
    |> case do
      :none -> :none
      _ -> board |> Enum.map(&String.graphemes/1) |> check_rows()
    end
  end

  defp check_rows(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce(:none, fn {row, i}, acc ->
      row
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, j}, acc ->
        if stone != "." do
          check_line(i, j, stone, board)
        else
          acc
        end
      end)
    end)
  end

  defp check_cols(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce(:none, fn {row, i}, acc ->
      row
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, j}, acc ->
        if stone != "." do
          check_line(j, i, stone, board)
        else
          acc
        end
      end)
    end)
  end

  defp check_diagonals(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce(:none, fn {row, i}, acc ->
      row
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, j}, acc ->
        if stone != "." do
          check_line(i, j, stone, board)
        else
          acc
        end
      end)
    end)
  end

  defp check_line(i, j, stone, board) do
    if Enum.at(board, i + 1) && Enum.at(board, i + 1) |> Enum.at(j) == stone &&
         Enum.at(board, i + 2) && Enum.at(board, i + 2) |> Enum.at(j) == stone do
      stone
    else
      :none
    end
  end
end