defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = Enum.map(board, &String.graphemes/1)

    width = length(Enum.at(board, 0))
    height = length(board)

    if connected?(board, :O, 0, width, height) do
      :O
    else
      if connected?(board, :X, 0, height, width) do
        :X
      else
        :none
      end
    end
  end

  defp connected?(board, player, start, width, height) do
    visited = :ets.new(:visited, [:set])
    result = dfs(board, player, start, visited, width, height)
    :ets.delete(:visited)
    result
  end

  defp dfs(board, player, pos, visited, width, height) do
    if pos < 0 or pos >= width * height or :ets.member(visited, pos) do
      false
    else
      :ets.insert(visited, {pos})
      x = div(pos, width)
      y = rem(pos, width)
      cell = Enum.at(Enum.at(board, x), y)

      if cell == player do
        if player == :O and x == height - 1 do
          true
        else
          if player == :X and y == width - 1 do
            true
          else
            directions = if player == :O, do: [{1, 0}, {0, 1}, {-1, 0}, {0, -1}, {1, -1}, {-1, 1}], else: [{1, 0}, {0, 1}, {-1, 0}, {0, -1}, {1, 1}, {-1, -1}]

            Enum.any?(directions, fn {dx, dy} ->
              dfs(board, player, x + dx + (y + dy) * width, visited, width, height)
            end)
          end
        end
      else
        false
      end
    end
  end
end