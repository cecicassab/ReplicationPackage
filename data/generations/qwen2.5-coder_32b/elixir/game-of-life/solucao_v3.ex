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
    for dx <- -1..1, dy <- -1..1, dx != 0 or dy != 0, reduce: 0 do
      acc -> acc + get_cell(matrix, x + dx, y + dy)
    end
  end

  defp get_cell(matrix, x, y) do
    matrix
    |> Enum.at(y, [])
    |> Enum.at(x, 0)
  end

  defp apply_rules(1, live_neighbors) when live_neighbors in [2, 3], do: 1
  defp apply_rules(0, 3), do: 1
  defp apply_rules(_, _), do: 0
end