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
    board = String.split(board, "\n")
    case Enum.at(board, y) do
      "O" -> {:ok, %{owner: :white, territory: explore_territory(board, pos, :white)}}
      "X" -> {:ok, %{owner: :black, territory: explore_territory(board, pos, :black)}}
      "." -> {:ok, %{owner: :none, territory: explore_territory(board, pos, :none)}}
      _ -> {:error, "Invalid board position"}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board = String.split(board, "\n")
    {white_territory, black_territory, none_territory} =
      Enum.reduce(0..(length(board) - 1), {[], [], []}, fn y, {white, black, none} ->
        Enum.reduce(0..(length(Enum.at(board, y)) - 1), {white, black, none}, fn x, {white, black, none} ->
          case Enum.at(board, y) do
            "O" ->
              {white ++ explore_territory(board, {x, y}, :white), black, none}
            "X" ->
              {white, black ++ explore_territory(board, {x, y}, :black), none}
            "." ->
              {white, black, none ++ explore_territory(board, {x, y}, :none)}
            _ ->
              {white, black, none}
          end
        end)
      end)
    %{white: white_territory, black: black_territory, none: none_territory}
  end

  defp explore_territory(board, pos, owner) do
    case Enum.member?(explore_neighbors(board, pos), pos) do
      true -> [pos] ++ Enum.flat_map(explore_neighbors(board, pos), fn neighbor -> explore_territory(board, neighbor, owner) end)
      false -> []
    end
  end

  defp explore_neighbors(board, {x, y}) do
    [
      {x + 1, y},
      {x - 1, y},
      {x, y + 1},
      {x, y - 1}
    ]
    |> Enum.filter(fn {nx, ny} -> nx >= 0 and nx < String.length(Enum.at(board, 0)) and ny >= 0 and ny < length(board) end)
  end
end