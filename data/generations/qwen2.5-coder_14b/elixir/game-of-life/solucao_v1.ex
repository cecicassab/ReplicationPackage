defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    matrix
    |> Enum.with_index()
    |> Enum.map(fn {row, y} ->
      row
      |> Enum.with_index()
      |> Enum.map(fn {cell, x} ->
        live_neighbors = count_live_neighbors(matrix, x, y)
        apply_rules(cell, live_neighbors)
      end)
    end)
  end

  defp count_live_neighbors(matrix, x, y) do
    directions = [
      {-1, -1}, {-1, 0}, {-1, 1},
      {0, -1},         {0, 1},
      {1, -1}, {1, 0}, {1, 1}
    ]

    directions
    |> Enum.map(&get_cell(matrix, x + elem(&1, 0), y + elem(&1, 1)))
    |> Enum.filter(&(&1 == 1))
    |> length()
  end

  defp get_cell(matrix, x, y) do
    if x >= 0 and x < length(matrix) and y >= 0 and y < length(Enum.at(matrix, x)) do
      Enum.at(Enum.at(matrix, x), y)
    else
      0
    end
  end

  defp apply_rules(cell, live_neighbors) do
    cond do
      cell == 1 and (live_neighbors == 2 or live_neighbors == 3) -> 1
      cell == 0 and live_neighbors == 3 -> 1
      true -> 0
    end
  end
end