defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    width = String.length(Enum.at(board, 0))
    height = length(board)

    board = Enum.map(board, &String.to_charlist/1)

    player_o_wins = check_player_wins(board, width, height, :O)
    player_x_wins = check_player_wins(board, width, height, :X)

    cond do
      player_o_wins -> :O
      player_x_wins -> :X
      true -> :none
    end
  end

  defp check_player_wins(board, width, height, player) do
    directions = [
      {:up, -1, 0},
      {:down, 1, 0},
      {:up_right, -1, 1},
      {:down_right, 1, 1},
      {:up_left, -1, -1},
      {:down_left, 1, -1}
    ]

    visited = for _ <- 0..(height - 1), _ <- 0..(width - 1), do: {0, 0}

    Enum.any?(directions, fn {direction, dr, dc} ->
      check_direction(board, width, height, player, visited, direction, dr, dc, 0, 0)
    end)
  end

  defp check_direction(board, width, height, player, visited, direction, dr, dc, r, c) do
    if r < 0 or r >= height or c < 0 or c >= width or Enum.at(Enum.at(board, r), c) != player or Enum.at(visited, r * width + c) do
      false
    else
      Enum.at(visited, r * width + c) = true

      case direction do
        :up -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
        :down -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
        :up_right -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
        :down_right -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
        :up_left -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
        :down_left -> check_direction(board, width, height, player, visited, direction, dr, dc, r + dr, c + dc)
      end
    end
  end
end