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
      ?O -> {:ok, %{owner: :white, territory: flood_fill(board, pos, :white)}}
      ?X -> {:ok, %{owner: :black, territory: flood_fill(board, pos, :black)}}
      _ -> {:error, "Position is not part of a territory"}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board = String.split(board, "\n") |> Enum.map(&String.to_charlist/1)
    {white, black, none} = Enum.reduce(0..(length(board) - 1), {[], [], []}, fn y, {white, black, none} ->
      Enum.reduce(0..(length(board) |> hd) - 1, {white, black, none}, fn x, {white, black, none} ->
        case Enum.at(board, y) |> Enum.at(x) do
          ?O ->
            {flood_fill(board, {x, y}, :white), black, none}
          ?X ->
            {white, flood_fill(board, {x, y}, :black), none}
          ? . ->
            {white, black, flood_fill(board, {x, y}, :none)}
          _ ->
            {white, black, none}
        end
      end)
    end)
    %{white: white, black: black, none: none}
  end

  defp flood_fill(board, pos, owner) do
    case Enum.member?(pos, :visited) do
      true -> []
      false ->
        {x, y} = pos
        Enum.concat([pos],
          case Enum.at(board, y) |> Enum.at(x) do
            ?O ->
              flood_fill(board, {x + 1, y}, owner) ++
              flood_fill(board, {x - 1, y}, owner) ++
              flood_fill(board, {x, y + 1}, owner) ++
              flood_fill(board, {x, y - 1}, owner)
            ?X ->
              flood_fill(board, {x + 1, y}, owner) ++
              flood_fill(board, {x - 1, y}, owner) ++
              flood_fill(board, {x, y + 1}, owner) ++
              flood_fill(board, {x, y - 1}, owner)
            ? . ->
              flood_fill(board, {x + 1, y}, owner) ++
              flood_fill(board, {x - 1, y}, owner) ++
              flood_fill(board, {x, y + 1}, owner) ++
              flood_fill(board, {x, y - 1}, owner)
            _ -> []
          end)
      end
  end
end