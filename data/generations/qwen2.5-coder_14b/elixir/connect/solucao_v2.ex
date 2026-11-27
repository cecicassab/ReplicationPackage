defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = Enum.map(board, &String.trim/1)
    width = length(hd(board))
    height = length(board)

    if connected?(board, :O, 0, width - 1, :top, :bottom) do
      :O
    else
      if connected?(board, :X, 0, height - 1, :left, :right) do
        :X
      else
        :none
      end
    end
  end

  defp connected?(board, player, start, end_, direction, opposite) do
    queue = [{start, 0}]
    visited = MapSet.new()

    while queue != [] do
      {x, y} = hd(queue)
      queue = tl(queue)

      if MapSet.member?(visited, {x, y}) do
        continue
      end

      visited = MapSet.put(visited, {x, y})

      if board |> Enum.at(y) |> String.at(x) == <<player>> do
        if x == end_ and direction == :top or y == end_ and direction == :left do
          true
        else
          new_positions =
            [
              {x + 1, y},
              {x - 1, y},
              {x, y + 1},
              {x, y - 1},
              {x + 1, y - 1},
              {x - 1, y + 1}
            ]
            |> Enum.filter(fn {nx, ny} ->
              nx >= 0 and nx < width and ny >= 0 and ny < height
            end)

          queue = queue ++ new_positions
        end
      end
    end

    false
  end
end