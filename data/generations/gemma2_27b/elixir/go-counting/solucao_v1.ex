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
    board = String.split(board, "\n") |> Enum.map(&String.to_charlist/1)
    case Enum.at(board, y) |> Enum.at(x) do
      ?O -> {:ok, %{owner: :white, territory: explore_territory(board, pos, :white)}}
      ?X -> {:ok, %{owner: :black, territory: explore_territory(board, pos, :black)}}
      _ -> {:error, "Position is not part of a territory"}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board = String.split(board, "\n") |> Enum.map(&String.to_charlist/1)
    {white, black, none} = Enum.reduce(0..(length(board)-1), {[], [], []}, fn y, {white, black, none} ->
      Enum.reduce(0..(length(Enum.at(board, y))-1), {white, black, none}, fn x, {white, black, none} ->
        case Enum.at(board, y) |> Enum.at(x) do
          ?O ->
            {explore_territory(board, {x, y}, :white), black, none}
          ?X ->
            {white, explore_territory(board, {x, y}, :black), none}
          ? . ->
            {white, black, explore_territory(board, {x, y}, :none)}
          _ ->
            {white, black, none}
        end
      end)
    end)
    %{white: white, black: black, none: none}
  end

  defp explore_territory(board, pos, owner) do
    case MapSet.member?(MapSet.new(Enum.map(pos, &Integer.to_string/1) |> Enum.join(",")), Integer.to_string(pos)) do
      true -> []
      false ->
        {x, y} = pos
        neighbors = [{x-1, y}, {x+1, y}, {x, y-1}, {x, y+1}]
        Enum.reduce(neighbors, [pos], fn {nx, ny}, territory ->
          case {Enum.at(board, ny) |> Enum.at(nx), nx >= 0 and nx < length(Enum.at(board, 0)) and ny >= 0 and ny < length(board)} do
            {?. , true} -> explore_territory(board, {nx, ny}, owner) ++ territory
            {owner, true} -> explore_territory(board, {nx, ny}, owner) ++ territory
            _ -> territory
          end
        end)
    end
  end
end