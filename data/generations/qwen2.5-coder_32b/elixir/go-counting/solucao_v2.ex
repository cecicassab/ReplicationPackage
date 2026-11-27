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
        owner -> {:ok, %{owner: owner, territory: MapSet.to_list(territory)}}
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
          owner -> %{acc | owner => acc[owner] ++ MapSet.to_list(territory)}
        end
      else
        acc
      end
    end)
    territories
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
    if MapSet.member?(visited, pos) or not in_bounds?(board, pos) or not empty?(board, pos) do
      visited
    else
      visited = MapSet.put(visited, pos)
      Enum.reduce(neighbors(pos), visited, fn neighbor, acc ->
        find_territory(board, neighbor, acc)
      end)
    end
  end

  defp neighbors({x, y}) do
    [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
  end

  defp territory_owner(board, territory) do
    owners = Enum.reduce(neighbors_of_territory(board, territory), MapSet.new(), fn pos, acc ->
      case board |> Enum.at(elem(pos, 0)) |> Enum.at(elem(pos, 1)) do
        "O" -> MapSet.put(acc, :white)
        "X" -> MapSet.put(acc, :black)
        _ -> acc
      end
    end)
    case owners do
      owners when map_size(owners) == 1 -> Enum.at(MapSet.to_list(owners), 0)
      _ -> :none
    end
  end

  defp neighbors_of_territory(board, territory) do
    territory
    |> Enum.flat_map(&neighbors/1)
    |> Enum.uniq()
    |> Enum.filter(&in_bounds?(board, &1))
    |> Enum.filter(&not empty?(board, &1))
  end
end