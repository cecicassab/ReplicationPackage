defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = parse_board(board)
    if connected?(board, :O, {0, 0}, {0, length(board) - 1}), do: :O,
    else if connected?(board, :X, {0, 0}, {length(hd(board)) - 1, 0}), do: :X,
    else: :none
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

  defp connected?(board, player, start, finish) do
    queue = :queue.from_list([start])
    visited = MapSet.new()

    connected?(board, player, queue, visited, finish)
  end

  defp connected?(_board, _player, :queue.empty, _visited, _finish), do: false

  defp connected?(board, player, queue, visited, finish) do
    {{x, y}, queue} = :queue.out(queue)

    if {x, y} == finish do
      true
    else
      visited = MapSet.put(visited, {x, y})
      neighbors = get_neighbors({x, y}, board)

      queue =
        neighbors
        |> Enum.filter(&(!MapSet.member?(visited, &1) and Map.get(board, &1) == to_string(player)))
        |> Enum.reduce(queue, &:queue.in/2)

      connected?(board, player, queue, visited, finish)
    end
  end

  defp get_neighbors({x, y}, board) do
    [
      {x - 1, y},
      {x + 1, y},
      {x, y - 1},
      {x, y + 1},
      {x - 1, y + 1},
      {x + 1, y - 1}
    ]
    |> Enum.filter(&Map.has_key?(board, &1))
  end
end