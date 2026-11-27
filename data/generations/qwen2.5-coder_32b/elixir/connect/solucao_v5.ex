defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = parse_board(board)
    if connected?(board, :O, {0, :any}), do: :O
    if connected?(board, :X, {:any, 0}), do: :X
    :none
  end

  defp parse_board(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce(%{}, fn {row, y}, acc ->
      row
      |> String.graphemes()
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {cell, x}, acc ->
        if cell in ["X", "O"] do
          Map.put(acc, {x, y}, cell)
        else
          acc
        end
      end)
    end)
  end

  defp connected?(board, player, {start_x, start_y}) do
    {end_x, end_y} = case player do
      :O -> {:any, map_size(board) - 1}
      :X -> {map_size(board) - 1, :any}
    end

    board
    |> Map.keys()
    |> Enum.filter(&start_point?(&1, {start_x, start_y}))
    |> Enum.any?(&dfs(board, player, &1, end_x, end_y, MapSet.new()))
  end

  defp start_point?({x, y}, {start_x, start_y}) do
    (start_x == :any and y == start_y) or (start_y == :any and x == start_x)
  end

  defp dfs(board, player, {x, y}, end_x, end_y, visited) do
    if end_point?({x, y}, {end_x, end_y}) do
      true
    else
      visited = MapSet.put(visited, {x, y})
      [{x + 1, y}, {x - 1, y}, {x, y + 1}, {x, y - 1}, {x + 1, y - 1}, {x - 1, y + 1}]
      |> Enum.filter(&Map.has_key?(board, &1))
      |> Enum.filter(&(&1 not in visited))
      |> Enum.filter(&(board[&1] == player))
      |> Enum.any?(&dfs(board, player, &1, end_x, end_y, visited))
    end
  end

  defp end_point?({x, y}, {end_x, end_y}) do
    (end_x == :any and y == end_y) or (end_y == :any and x == end_x)
  end
end