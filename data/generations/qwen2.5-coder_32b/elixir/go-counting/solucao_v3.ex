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
    {width, height} = board_size(board)
    all_positions = for x <- 0..(width-1), y <- 0..(height-1), do: {x, y}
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

  defp board_size(board) do
    {length(hd(board)), length(board)}
  end

  defp in_bounds?(board, {x, y}) do
    {width, height} = board_size(board)
    x >= 0 and x < width and y >= 0 and y < height
  end

  defp empty?(board, {x, y}) do
    board
    |> Enum.at(y)
    |> Enum.at(x) == " "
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
    [{x-1, y}, {x+1, y}, {x, y-1}, {x, y+1}]
  end

  defp territory_owner(board, territory) do
    owners = Enum.reduce(neighbors_of_territory(board, territory), MapSet.new(), fn neighbor, acc ->
      case board |> Enum.at(elem(neighbor, 1)) |> Enum.at(elem(neighbor, 0)) do
        "O" -> MapSet.put(acc, :black)
        "X" -> MapSet.put(acc, :white)
        _ -> acc
      end
    end)
    case MapSet.size(owners) do
      0 -> :none
      1 -> Enum.at(MapSet.to_list(owners), 0)
      _ -> :none
    end
  end

  defp neighbors_of_territory(board, territory) do
    territory
    |> Enum.flat_map(&neighbors/1)
    |> Enum.uniq()
    |> Enum.filter(&in_bounds?(board, &1))
    |> Enum.filter(&not(MapSet.member?(territory, &1)))
  end
end