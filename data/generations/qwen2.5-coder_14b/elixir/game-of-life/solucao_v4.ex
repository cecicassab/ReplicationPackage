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
        live_neighbors_count = count_live_neighbors(matrix, x, y)
        apply_rules(cell, live_neighbors_count)
      end)
    end)
  end

  defp count_live_neighbors(matrix, x, y) do
    for dy <- -1..1, dx <- -1..1, {dx, dy} != {0, 0} do
      neighbor_x = x + dx
      neighbor_y = y + dy
      if neighbor_x >= 0 and neighbor_x < length(Enum.at(matrix, 0)) and neighbor_y >= 0 and neighbor_y < length(matrix) do
        Enum.at(Enum.at(matrix, neighbor_y), neighbor_x)
      else
        0
      end
    end
    |> Enum.sum()
  end

  defp apply_rules(cell, live_neighbors_count) do
    cond do
      cell == 1 and (live_neighbors_count == 2 or live_neighbors_count == 3) -> 1
      cell == 0 and live_neighbors_count == 3 -> 1
      true -> 0
    end
  end
end