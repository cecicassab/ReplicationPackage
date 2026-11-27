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
    case parse_board(board) do
      {:ok, grid} ->
        case find_territory(grid, pos) do
          {:ok, {owner, territory}} -> {:ok, %{owner: owner, territory: territory}}
          {:error, reason} -> {:error, reason}
        end
      {:error, reason} -> {:error, reason}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    case parse_board(board) do
      {:ok, grid} ->
        Enum.reduce(grid, %{white: [], black: [], none: []}, fn {{x, y}, value}, acc ->
          case find_territory(grid, {x, y}) do
            {:ok, {:none, territory}} -> %{acc | none: acc.none ++ territory}
            {:ok, {:white, territory}} -> %{acc | white: acc.white ++ territory}
            {:ok, {:black, territory}} -> %{acc | black: acc.black ++ territory}
            _ -> acc
          end
        end)
      {:error, _} -> %{white: [], black: [], none: []}
    end
  end

  defp parse_board(board) do
    rows = String.split(board, "\n", trim: true)
    case Enum.all?(rows, fn row -> String.length(row) == String.length(hd(rows)) end) do
      true ->
        grid = for {row, y} <- Enum.with_index(rows, 1),
                   {char, x} <- String.codepoints(row) |> Enum.with_index(1),
                   char in [" ", "O", "X"],
                   into: %{},
                   do: {{x, y}, char}
        {:ok, grid}
      false -> {:error, "Invalid board"}
    end
  end

  defp find_territory(grid, pos) do
    case Map.get(grid, pos) do
      " " -> flood_fill(grid, pos, [])
      _ -> {:error, "Position is not empty"}
    end
  end

  defp flood_fill(grid, pos, visited) do
    case Map.get(grid, pos) do
      nil -> {:error, "Position out of bounds"}
      " " ->
        new_visited = [pos | visited]
        neighbors = [{pos |> elem(0) - 1, pos |> elem(1)}, {pos |> elem(0) + 1, pos |> elem(1)},
                     {pos |> elem(0), pos |> elem(1) - 1}, {pos |> elem(0), pos |> elem(1) + 1}]
        {owner, territory} = Enum.reduce(neighbors, {:none, new_visited}, fn neighbor, {owner, territory} ->
          case flood_fill(grid, neighbor, territory) do
            {:error, _} -> {owner, territory}
            {:ok, {:none, new_territory}} -> {owner, Enum.uniq(new_territory ++ territory)}
            {:ok, {new_owner, new_territory}} ->
              case owner do
                :none -> {new_owner, Enum.uniq(new_territory ++ territory)}
                ^new_owner -> {owner, Enum.uniq(new_territory ++ territory)}
                _ -> {:multiple, Enum.uniq(new_territory ++ territory)}
              end
          end
        end)
        case owner do
          :multiple -> {:error, "Territory has multiple owners"}
          _ -> {:ok, {owner, territory}}
        end
      "O" -> {:ok, {:white, visited}}
      "X" -> {:ok, {:black, visited}}
    end
  end
end