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
        "." -> {:ok, find_territory(board_list, pos, [], :none)}
        "W" -> {:ok, find_territory(board_list, pos, [], :white)}
        "B" -> {:ok, find_territory(board_list, pos, [], :black)}
        _ -> {:error, "Invalid board character"}
      end
    end
  end

  defp find_territory(board_list, {x, y} = pos, visited, owner) do
    if pos in visited do
      %{owner: owner, territory: visited}
    else
      neighbors = [
        {x - 1, y},
        {x + 1, y},
        {x, y - 1},
        {x, y + 1}
      ]

      {new_owner, new_visited} =
        Enum.reduce(neighbors, {owner, [pos | visited]}, fn neighbor, {acc_owner, acc_visited} ->
          case Enum.at(Enum.at(board_list, elem(neighbor, 1)), elem(neighbor, 0)) do
            "." ->
              {new_owner, new_visited} = find_territory(board_list, neighbor, acc_visited, acc_owner)
              {new_owner, new_visited}

            "W" ->
              if acc_owner == :none or acc_owner == :white do
                {:white, acc_visited ++ [neighbor]}
              else
                {:none, acc_visited}
              end

            "B" ->
              if acc_owner == :none or acc_owner == :black do
                {:black, acc_visited ++ [neighbor]}
              else
                {:none, acc_visited}
              end

            _ ->
              {acc_owner, acc_visited}
          end
        end)

      %{owner: new_owner, territory: new_visited}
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
    visited = MapSet.new()

    Enum.reduce(0..(height - 1), %{white: [], black: [], none: []}, fn y, acc ->
      Enum.reduce(0..(width - 1), acc, fn x, acc ->
        pos = {x, y}

        if not MapSet.member?(visited, pos) do
          case territory(board, pos) do
            {:ok, %{owner: :white, territory: territory}} ->
              Map.put(acc, :white, acc.white ++ territory)

            {:ok, %{owner: :black, territory: territory}} ->
              Map.put(acc, :black, acc.black ++ territory)

            {:ok, %{owner: :none, territory: territory}} ->
              Map.put(acc, :none, acc.none ++ territory)

            _ ->
              acc
          end
          |> Map.update!(:visited, &MapSet.put(&1, pos))
        else
          acc
        end
      end)
    end)
  end
end