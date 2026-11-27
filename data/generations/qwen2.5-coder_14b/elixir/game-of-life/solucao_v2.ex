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
    for dy <- -1..1, dx <- -1..1, {dx, dy} != {0, 0} do
      get_cell(matrix, x + dx, y + dy)
    end
    |> Enum.sum()
  end

  defp get_cell(matrix, x, y) do
    if x >= 0 and y >= 0 and x < length(Enum.at(matrix, 0)) and y < length(matrix) do
      Enum.at(Enum.at(matrix, y), x)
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