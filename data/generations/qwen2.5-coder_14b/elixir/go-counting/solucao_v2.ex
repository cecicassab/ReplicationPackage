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
        "O" -> {:ok, %{owner: :white, territory: find_territory(board_list, {x, y}, [], [])}}
        "I" -> {:ok, %{owner: :black, territory: find_territory(board_list, {x, y}, [], [])}}
        _ -> {:error, "Invalid board character"}
      end
    end
  end

  defp find_territory(board_list, {x, y}, visited, territory) do
    if {x, y} in visited do
      territory
    else
      new_visited = [{x, y} | visited]
      new_territory = [{x, y} | territory]

      neighbors = [
        {x - 1, y},
        {x + 1, y},
        {x, y - 1},
        {x, y + 1}
      ]

      Enum.reduce(neighbors, new_territory, fn {nx, ny}, acc ->
        if nx >= 0 and nx < String.length(Enum.at(board_list, 0)) and ny >= 0 and ny < length(board_list) do
          case Enum.at(Enum.at(board_list, ny), nx) do
            "." -> find_territory(board_list, {nx, ny}, new_visited, acc)
            "O" -> acc
            "I" -> acc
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

    for y <- 0..(height - 1), x <- 0..(width - 1) do
      case Enum.at(Enum.at(board_list, y), x) do
        "." -> {:none, {x, y}}
        "O" -> {:white, {x, y}}
        "I" -> {:black, {x, y}}
        _ -> {:none, {x, y}}
      end
    end
    |> Enum.group_by(&elem(&1, 0))
    |> Enum.map(fn
      {:none, positions} -> {:none, Enum.map(positions, &elem(&1, 1))}
      {:white, positions} -> {:white, Enum.map(positions, &elem(&1, 1))}
      {:black, positions} -> {:black, Enum.map(positions, &elem(&1, 1))}
    end)
    |> Enum.into(%{})
  end
end