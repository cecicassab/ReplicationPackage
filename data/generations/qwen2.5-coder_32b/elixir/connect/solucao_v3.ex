defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = parse_board(board)
    if connected?(board, :O, {0, 0}, {0, length(board) - 1}) do
      :O
    else if connected?(board, :X, {0, 0}, {length(hd(board)) - 1, 0}) do
      :X
    else
      :none
    end
  end

  defp parse_board(board) do
    board
    |> Enum.map(&String.graphemes/1)
    |> Enum.with_index()
    |> Enum.reduce(%{}, fn {row, y}, acc ->
      row
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {cell, x}, acc ->
        Map.put(acc, {x, y}, cell)
      end)
    end)
  end

  defp connected?(board, player, start, end_pos) do
    queue = :queue.from_list([start])
    visited = MapSet.new()

    bfs(board, player, queue, visited, end_pos)
  end

  defp bfs(_board, _player, :queue.empty, _visited, _end_pos), do: false

  defp bfs(board, player, queue, visited, end_pos) do
    {{x, y}, queue} = :queue.out(queue)

    if {x, y} == end_pos do
      true
    else
      visited = MapSet.put(visited, {x, y})
      neighbors = get_neighbors({x, y}, board)

      queue =
        neighbors
        |> Enum.filter(&(!MapSet.member?(visited, &1) and Map.get(board, &1) == to_string(player)))
        |> Enum.reduce(queue, &:queue.in/2)

      bfs(board, player, queue, visited, end_pos)
    end
  end

  defp get_neighbors({x, y}, board) do
    width = length(hd(board))
    height = length(board)

    [
      {x - 1, y},
      {x + 1, y},
      {x, y - 1},
      {x, y + 1},
      {x - 1, y + 1},
      {x + 1, y - 1}
    ]
    |> Enum.filter(fn {nx, ny} -> nx >= 0 and nx < width and ny >= 0 and ny < height end)
  end
end