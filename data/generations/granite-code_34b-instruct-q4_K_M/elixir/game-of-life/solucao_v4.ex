defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, &process_row(&1, 0))
  end

  defp process_row(row, y) do
    Enum.map(row, &process_cell(&1, y))
  end

  defp process_cell(cell, y) do
    case cell do
      1 ->
        live_neighbors_count(cell, y)
        |> live_cell_rule()
      0 ->
        live_neighbors_count(cell, y)
        |> dead_cell_rule()
    end
  end

  defp live_neighbors_count(cell, y) do
    Enum.reduce(matrix, 0, fn row, acc ->
      Enum.reduce(row, acc, fn
        cell, acc when cell == 1 and y != 0 -> acc + 1
        cell, acc when cell == 1 and y == 0 -> acc + 1
        _, acc -> acc
      end)
    end)
  end

  defp live_cell_rule(2), do: 1
  defp live_cell_rule(3), do: 1
  defp live_cell_rule(_), do: 0

  defp dead_cell_rule(3), do: 1
  defp dead_cell_rule(_), do: 0
end