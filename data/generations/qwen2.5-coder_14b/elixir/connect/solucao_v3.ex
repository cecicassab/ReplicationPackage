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

    o_win? = has_path?(o_positions, {0, 0}, {width - 1, height - 1}, width, height)
    x_win? = has_path?(x_positions, {0, 0}, {height - 1, width - 1}, height, width)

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
      |> Enum.filter(fn {char, x} -> char == player end)
      |> Enum.map(fn {_, x} -> {x, y} end)
    end)
  end

  defp has_path?(positions, start, end_pos, width, height) do
    visited = MapSet.new()
    queue = [start]

    while queue != [] do
      {x, y} = hd(queue)
      queue = tl(queue)

      if {x, y} == end_pos do
        return true
      end

      visited = MapSet.put(visited, {x, y})

      neighbors = [
        {x - 1, y},
        {x + 1, y},
        {x, y - 1},
        {x, y + 1},
        {x - 1, y + 1},
        {x + 1, y - 1}
      ]

      queue =
        Enum.filter(neighbors, fn {nx, ny} ->
          nx >= 0 and nx < width and ny >= 0 and ny < height and
            {nx, ny} in positions and not MapSet.member?(visited, {nx, ny})
        end) ++ queue
    end

    false
  end
end