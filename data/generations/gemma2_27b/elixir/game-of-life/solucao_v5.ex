defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(0..(length(matrix) - 1), fn row ->
      Enum.map(0..(length(Enum.at(matrix, 0)) - 1), fn col ->
        live_neighbors = count_live_neighbors(matrix, row, col)
        case {Enum.at(matrix, row) |> Enum.at(col), live_neighbors} do
          {1, 2} -> 1
          {1, 3} -> 1
          {0, 3} -> 1
          _ -> 0
        end
      end)
    end)
  end

  defp count_live_neighbors(matrix, row, col) do
    Enum.reduce((-1..1), 0, fn row_offset, acc ->
      Enum.reduce((-1..1), acc, fn col_offset, acc ->
        unless row_offset == 0 and col_offset == 0 do
          new_row = row + row_offset
          new_col = col + col_offset
          if new_row >= 0 and new_row < length(matrix) and new_col >= 0 and new_col < length(Enum.at(matrix, 0)) do
            acc + Enum.at(Enum.at(matrix, new_row), new_col)
          else
            acc
          end
        else
          acc
        end
      end)
    end)
  end
end