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
    board_list = String.split(board, "\n")
    height = length(board_list)
    width = String.length(Enum.at(board_list, 0))

    if x < 0 or x >= width or y < 0 or y >= height do
      {:error, "Position out of bounds"}
    else
      case Enum.at(Enum.at(board_list, y), x) do
        "." -> find_territory(board_list, pos, [], :none)
        "B" -> {:ok, %{owner: :black, territory: []}}
        "W" -> {:ok, %{owner: :white, territory: []}}
        _ -> {:error, "Invalid board character"}
      end
    end
  end

  defp find_territory(board_list, pos, visited, owner) do
    {x, y} = pos
    neighbors = [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
    height = length(board_list)
    width = String.length(Enum.at(board_list, 0))

    neighbors
    |> Enum.filter(fn {nx, ny} -> nx >= 0 and nx < width and ny >= 0 and ny < height end)
    |> Enum.filter(fn npos -> not Enum.member?(visited, npos) end)
    |> Enum.reduce({owner, visited}, fn npos, {acc_owner, acc_visited} ->
      case Enum.at(Enum.at(board_list, elem(npos, 1)), elem(npos, 0)) do
        "." ->
          {acc_owner, acc_visited ++ [npos]}
        "B" ->
          if acc_owner == :white do
            {:none, acc_visited ++ [npos]}
          else
            {:black, acc_visited ++ [npos]}
          end
        "W" ->
          if acc_owner == :black do
            {:none, acc_visited ++ [npos]}
          else
            {:white, acc_visited ++ [npos]}
          end
        _ ->
          {:none, acc_visited ++ [npos]}
      end
    end)
    |> case do
      {:none, _} -> {:ok, %{owner: :none, territory: []}}
      {owner, visited} -> {:ok, %{owner: owner, territory: visited}}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board_list = String.split(board, "\n")
    height = length(board_list)
    width = String.length(Enum.at(board_list, 0))
    positions = for y <- 0..(height - 1), x <- 0..(width - 1), do: {x, y}

    Enum.reduce(positions, %{white: [], black: [], none: []}, fn pos, acc ->
      case territory(board, pos) do
        {:ok, %{owner: :white, territory: territory}} ->
          Map.put(acc, :white, acc.white ++ territory)
        {:ok, %{owner: :black, territory: territory}} ->
          Map.put(acc, :black, acc.black ++ territory)
        {:ok, %{owner: :none, territory: territory}} ->
          Map.put(acc, :none, acc.none ++ territory)
        _ -> acc
      end
    end)
  end
end