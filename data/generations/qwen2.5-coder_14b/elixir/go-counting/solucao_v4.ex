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
    board_size = length(board_list)

    if x < 0 or x >= board_size or y < 0 or y >= board_size do
      {:error, "Position out of bounds"}
    else
      case Enum.at(Enum.at(board_list, x), y) do
        " " ->
          territory = find_territory(board_list, {x, y}, [], [])
          owner = determine_owner(board_list, territory)
          {:ok, %{owner: owner, territory: territory}}

        _ ->
          {:error, "Position is not an empty intersection"}
      end
    end
  end

  defp find_territory(board, {x, y}, visited, territory) do
    if {x, y} in visited do
      territory
    else
      neighbors = [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
      board_size = length(board)

      new_territory =
        Enum.reduce(neighbors, territory, fn {nx, ny}, acc ->
          if nx >= 0 and nx < board_size and ny >= 0 and ny < board_size do
            case Enum.at(Enum.at(board, nx), ny) do
              " " -> find_territory(board, {nx, ny}, [{x, y} | visited], [{nx, ny} | acc])
              _ -> acc
            end
          else
            acc
          end
        end)

      new_territory
    end
  end

  defp determine_owner(board, territory) do
    neighbors =
      Enum.flat_map(territory, fn {x, y} ->
        [{x - 1, y}, {x + 1, y}, {x, y - 1}, {x, y + 1}]
      end)

    board_size = length(board)

    Enum.reduce(neighbors, :none, fn {nx, ny}, acc ->
      if nx >= 0 and nx < board_size and ny >= 0 and ny < board_size do
        case Enum.at(Enum.at(board, nx), ny) do
          "B" -> :black
          "W" -> :white
          _ -> acc
        end
      else
        acc
      end
    end)
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board_list = String.split(board, "\n")
    board_size = length(board_list)
    positions = for x <- 0..(board_size - 1), y <- 0..(board_size - 1), do: {x, y}

    Enum.reduce(positions, %{white: [], black: [], none: []}, fn pos, acc ->
      case territory(board, pos) do
        {:ok, %{owner: :white, territory: territory}} ->
          %{acc | white: acc.white ++ territory}

        {:ok, %{owner: :black, territory: territory}} ->
          %{acc | black: acc.black ++ territory}

        {:ok, %{owner: :none, territory: territory}} ->
          %{acc | none: acc.none ++ territory}

        _ ->
          acc
      end
    end)
  end
end