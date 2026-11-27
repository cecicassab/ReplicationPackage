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
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.map(&Enum.with_index/1)
    |> Enum.at(y)
    |> Enum.at(x)
    |> case do
      "O" -> {:error, "Position is occupied"}
      "I" -> {:error, "Position is ignored"}
      " " -> find_territory(board, pos, :none, [])
    end
  end

  defp find_territory(board, {x, y} = pos, owner, visited) do
    neighbors = [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
    valid_neighbors = Enum.filter(neighbors, fn {nx, ny} -> nx >= 0 and nx < String.length(Enum.at(String.split(board, "\n"), y)) and ny >= 0 and ny < String.length(String.split(board, "\n")) end)

    new_visited = [pos | visited]

    Enum.reduce_while(valid_neighbors, {:ok, owner, new_visited}, fn neighbor, {:ok, current_owner, current_visited} ->
      case territory(board, neighbor) do
        {:ok, %{owner: ^current_owner, territory: territory}} ->
          {:cont, {:ok, %{owner: current_owner, territory: Enum.uniq(territory ++ current_visited)}}}
        {:ok, %{owner: new_owner, territory: territory}} when new_owner != :none ->
          {:halt, {:ok, %{owner: new_owner, territory: Enum.uniq(territory ++ current_visited)}}}
        {:error, _} ->
          {:cont, {:ok, %{owner: current_owner, territory: Enum.uniq(current_visited)}}}
      end
    end)
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.map(&Enum.with_index/1)
    |> Enum.reduce(%{white: [], black: [], none: []}, fn row, _y ->
      Enum.reduce(row, %{}, fn {char, {x, y}}, acc ->
        case char do
          "O" -> Map.put(acc, {x, y}, :black)
          " " -> Map.put(acc, {x, y}, :none)
          _ -> acc
        end
      end)
    end)
    |> Enum.reduce(%{white: [], black: [], none: []}, fn {pos, owner}, acc ->
      case Map.get(acc, pos) do
        nil ->
          {:ok, territory} = territory(board, pos)
          Map.update!(acc, territory.owner, fn list -> [territory.territory | list] end)
        _ ->
          acc
      end
    end)
  end
end