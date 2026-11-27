defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = parse_board(board)
    if connected?(board, :O, {0, 0}, {length(board) - 1, 0}, &down_right/2) do
      :O
    else
      if connected?(board, :X, {0, 0}, {0, length(hd(board)) - 1}, &right/2) do
        :X
      else
        :none
      end
    end
  end

  defp parse_board(board) do
    board
    |> Enum.map(&String.graphemes/1)
  end

  defp connected?(board, player, start, end_pos, next_fn) do
    queue = :queue.from_list([start])
    visited = MapSet.new()

    connected?(board, player, queue, visited, end_pos, next_fn)
  end

  defp connected?(_board, _player, queue, _visited, _end_pos, _next_fn) when :queue.is_empty(queue) do
    false
  end

  defp connected?(board, player, queue, visited, end_pos, next_fn) do
    {{x, y}, queue} = :queue.out(queue)

    if {x, y} == end_pos do
      true
    else
      visited = MapSet.put(visited, {x, y})
      neighbors = next_fn.(board, {x, y})
      new_queue = Enum.reduce(neighbors, queue, fn pos, q -> add_to_queue(q, pos, visited, player) end)

      connected?(board, player, new_queue, visited, end_pos, next_fn)
    end
  end

  defp add_to_queue(queue, {x, y}, visited, player) do
    if in_bounds?(x, y) and not MapSet.member?(visited, {x, y}) and get_player_at({x, y}) == player do
      :queue.in({x, y}, queue)
    else
      queue
    end
  end

  defp in_bounds?(x, y) do
    x >= 0 and y >= 0 and x < length(@board) and y < length(hd(@board))
  end

  defp get_player_at({x, y}) do
    Enum.at(Enum.at(@board, x), y)
  end

  defp down_right(board, {x, y}) do
    [
      {x, y + 1},
      {x + 1, y},
      {x + 1, y + 1}
    ]
    |> Enum.filter(&in_bounds?(elem(&1, 0), elem(&1, 1)))
    |> Enum.filter(&(&1 != {x, y}))
  end

  defp right(board, {x, y}) do
    [
      {x, y + 1},
      {x + 1, y},
      {x - 1, y + 1}
    ]
    |> Enum.filter(&in_bounds?(elem(&1, 0), elem(&1, 1)))
    |> Enum.filter(&(&1 != {x, y}))
  end
end