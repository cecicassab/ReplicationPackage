defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = Enum.map(board, &String.trim/1)

    width = length(hd(board))
    height = length(board)

    o_positions = find_positions(board, "O")
    x_positions = find_positions(board, "X")

    o_win? = has_path?(o_positions, 0, width - 1, height)
    x_win? = has_path?(x_positions, 0, height - 1, width)

    cond do
      o_win? -> :O
      x_win? -> :X
      true -> :none
    end
  end

  defp find_positions(board, player) do
    Enum.with_index(board)
    |> Enum.flat_map(fn {row, y} ->
      Enum.with_index(String.graphemes(row))
      |> Enum.filter(fn {cell, x} -> cell == player end)
      |> Enum.map(fn {_, x} -> {x, y} end)
    end)
  end

  defp has_path?(positions, start, finish, size) do
    visited = MapSet.new()
    queue = :queue.new()

    queue = :queue.in({start, 0}, queue)

    while_not_empty(queue, visited, positions, finish, size)
  end

  defp while_not_empty(queue, visited, positions, finish, size) do
    case :queue.out(queue) do
      {{:value, {current, distance}}, queue} ->
        if MapSet.member?(visited, current) do
          while_not_empty(queue, visited, positions, finish, size)
        else
          visited = MapSet.put(visited, current)

          if current == finish do
            true
          else
            neighbors =
              Enum.filter([{current - 1, distance + 1}, {current + 1, distance + 1}, {current, distance + 1}], fn {x, _} ->
                x >= 0 and x < size
              end)

            {new_queue, new_visited} =
              Enum.reduce(neighbors, {queue, visited}, fn {x, d}, {q, v} ->
                if MapSet.member?(positions, {x, d}) and not MapSet.member?(v, {x, d}) do
                  {:queue.in({x, d}, q), MapSet.put(v, {x, d})}
                else
                  {q, v}
                end
              end)

            while_not_empty(new_queue, new_visited, positions, finish, size)
          end
        end
      {:empty, _} ->
        false
    end
  end
end