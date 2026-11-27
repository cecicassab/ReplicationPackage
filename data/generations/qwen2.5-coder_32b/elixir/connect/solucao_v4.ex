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
    Enum.map(board, fn row -> String.graphemes(row) |> Enum.with_index() |> Enum.filter(&elem(&1, 0) != " ") |> Enum.map(&elem(&1, 0)) end)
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
      queue = Enum.reduce(neighbors, queue, fn pos, q -> 
        if in_bounds?(board, pos) and elem(get_at(board, pos), 0) == player and not MapSet.member?(visited, pos) do
          :queue.in(pos, q)
        else
          q
        end
      end)
      connected?(board, player, queue, visited, end_pos, next_fn)
    end
  end

  defp down_right(board, {x, y}) do
    [
      {x, y + 1},
      {x + 1, y},
      {x + 1, y + 1}
    ]
  end

  defp right(board, {x, y}) do
    [
      {x, y + 1},
      {x + 1, y},
      {x - 1, y + 1}
    ]
  end

  defp in_bounds?(board, {x, y}) do
    x >= 0 and x < length(board) and y >= 0 and y < length(Enum.at(board, x))
  end

  defp get_at(board, {x, y}) do
    Enum.at(Enum.at(board, x), y)
  end
end