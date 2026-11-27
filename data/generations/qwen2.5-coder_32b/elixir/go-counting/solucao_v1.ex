defmodule GoCounting do
  @type position :: {integer, integer}
  @type owner :: %{owner: atom, territory: [position]}
  @type territories :: %{white: [position], black: [position], none: [position]}

  @doc """
  Return the owner and territory around a position
  """
  @spec territory(board :: String.t(), position :: position) ::
          {:ok, owner} | {:error, String.t()}
  def territory(board, {x, y} = pos) do
    board = parse_board(board)
    if in_bounds?(board, pos) and empty?(board, pos) do
      territory = find_territory(board, pos, MapSet.new())
      case territory_owner(board, territory) do
        :none -> {:ok, %{owner: :none, territory: MapSet.to_list(territory)}}
        color -> {:ok, %{owner: color, territory: MapSet.to_list(territory)}}
      end
    else
      {:error, "Invalid position"}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board = parse_board(board)
    all_positions = for x <- 0..(length(board) - 1), y <- 0..(length(hd(board)) - 1), do: {x, y}
    territories = Enum.reduce(all_positions, %{white: [], black: [], none: []}, fn pos, acc ->
      if empty?(board, pos) do
        territory = find_territory(board, pos, MapSet.new())
        case territory_owner(board, territory) do
          :none -> %{acc | none: acc.none ++ MapSet.to_list(territory)}
          color -> %{acc | color => acc[color] ++ MapSet.to_list(territory)}
        end
      else
        acc
      end
    end)
    %{white: Enum.uniq(territories.white), black: Enum.uniq(territories.black), none: Enum.uniq(territories.none)}
  end

  defp parse_board(board) do
    board
    |> String.split("\n", trim: true)
    |> Enum.map(&String.graphemes/1)
  end

  defp in_bounds?(board, {x, y}) do
    x >= 0 and x < length(board) and y >= 0 and y < length(hd(board))
  end

  defp empty?(board, {x, y}) do
    board |> Enum.at(x) |> Enum.at(y) == " "
  end

  defp find_territory(board, pos, visited) do
    if MapSet.member?(visited, pos) do
      visited
    else
      visited = MapSet.put(visited, pos)
      Enum.reduce(neighbors(pos), visited, fn neighbor, acc ->
        if in_bounds?(board, neighbor) and empty?(board, neighbor) do
          find_territory(board, neighbor, acc)
        else
          acc
        end
      end)
    end
  end

  defp neighbors({x, y}) do
    [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
  end

  defp territory_owner(board, territory) do
    owners = Enum.reduce(neighbors(Enum.to_list(territory)), [], fn {x, y}, acc ->
      if in_bounds?(board, {x, y}) do
        case board |> Enum.at(x) |> Enum.at(y) do
          "B" -> [:black | acc]
          "W" -> [:white | acc]
          _ -> acc
        end
      else
        acc
      end
    end)
    case Enum.uniq(owners) do
      [] -> :none
      [owner] -> owner
      _ -> :none
    end
  end
end