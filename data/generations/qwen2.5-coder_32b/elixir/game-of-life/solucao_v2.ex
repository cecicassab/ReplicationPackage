defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    for {row, y} <- Enum.with_index(matrix) do
      for {cell, x} <- Enum.with_index(row) do
        live_neighbors = count_live_neighbors(matrix, x, y)
        apply_rules(cell, live_neighbors)
      end
    end
  end

  defp count_live_neighbors(matrix, x, y) do
    for dx <- -1..1, dy <- -1..1, dx != 0 or dy != 0 do
      get_cell(matrix, x + dx, y + dy)
    end
    |> Enum.sum()
  end

  defp get_cell(matrix, x, y) do
    with true <- x >= 0 and y >= 0,
         row when not is_nil(row) <- Enum.at(matrix, y),
         cell when not is_nil(cell) <- Enum.at(row, x) do
      cell
    else
      _ -> 0
    end
  end

  defp apply_rules(1, live_neighbors) when live_neighbors in [2, 3], do: 1
  defp apply_rules(0, 3), do: 1
  defp apply_rules(_, _), do: 0
end