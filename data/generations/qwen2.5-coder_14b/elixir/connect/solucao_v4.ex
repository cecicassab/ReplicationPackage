defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board = Enum.map(board, &String.trim/1)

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
    visited = MapSet.new()

    dfs(board, player, start, width, height, visited)
  end

  defp dfs(board, player, pos, width, height, visited) do
    if MapSet.member?(visited, pos) do
      false
    else
      visited = MapSet.put(visited, pos)

      case get_cell(board, pos, width) do
        ^player ->
          if player == :O do
            pos == width - 1
          else
            pos == height - 1
          end

        _ ->
          directions =
            if player == :O do
              [{0, 1}, {1, 0}, {1, 1}, {0, -1}, {-1, 0}, {-1, -1}]
            else
              [{0, 1}, {1, 0}, {1, 1}, {0, -1}, {-1, 0}, {-1, -1}]
            end

          Enum.any?(directions, fn {dx, dy} ->
            new_pos = {elem(pos, 0) + dx, elem(pos, 1) + dy}
            dfs(board, player, new_pos, width, height, visited)
          end)
      end
    end
  end

  defp get_cell(board, {x, y}, width) do
    if x < 0 or x >= width or y < 0 or y >= length(board) do
      nil
    else
      Enum.at(Enum.at(board, y), x)
    end
  end
end