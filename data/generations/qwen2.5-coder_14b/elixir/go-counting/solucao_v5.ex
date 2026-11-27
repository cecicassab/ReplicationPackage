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
        "." -> {:ok, %{owner: :none, territory: find_territory(board_list, {x, y}, [], [])}}
        "W" -> {:ok, %{owner: :white, territory: []}}
        "B" -> {:ok, %{owner: :black, territory: []}}
        _ -> {:error, "Invalid board character"}
      end
    end
  end

  defp find_territory(board, {x, y}, visited, territory) do
    if {x, y} in visited do
      territory
    else
      new_visited = [{x, y} | visited]
      neighbors = [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
      new_territory = [{x, y} | territory]

      Enum.reduce(neighbors, new_territory, fn {nx, ny}, acc ->
        if nx >= 0 and nx < String.length(Enum.at(board, ny)) and ny >= 0 and ny < length(board) do
          case Enum.at(Enum.at(board, ny), nx) do
            "." -> find_territory(board, {nx, ny}, new_visited, acc)
            "W" -> acc
            "B" -> acc
            _ -> acc
          end
        else
          acc
        end
      end)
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
    all_positions = for y <- 0..(height - 1), x <- 0..(width - 1), do: {x, y}

    Enum.reduce(all_positions, %{white: [], black: [], none: []}, fn pos, acc ->
      case territory(board, pos) do
        {:ok, %{owner: :white, territory: []}} -> acc
        {:ok, %{owner: :black, territory: []}} -> acc
        {:ok, %{owner: :none, territory: territory}} ->
          Map.update!(acc, :none, fn none -> none ++ territory end)
        {:ok, %{owner: :white, territory: territory}} ->
          Map.update!(acc, :white, fn white -> white ++ territory end)
        {:ok, %{owner: :black, territory: territory}} ->
          Map.update!(acc, :black, fn black -> black ++ territory end)
        {:error, _} -> acc
      end
    end)
  end
end