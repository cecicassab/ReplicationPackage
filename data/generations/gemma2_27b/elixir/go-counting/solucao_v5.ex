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
      "O" -> {:ok, %{owner: :white, territory: flood_fill(board, pos, :white)}}
      "X" -> {:ok, %{owner: :black, territory: flood_fill(board, pos, :black)}}
      "." -> {:ok, %{owner: :none, territory: flood_fill(board, pos, :none)}}
      _ -> {:error, "Invalid board position"}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board = String.split(board, "\n")
    {white, black, none} = Enum.reduce(0..(length(board)-1), {[], [], []}, fn y, {white, black, none} ->
      Enum.reduce(0..(length(Enum.at(board, y))-1), {white, black, none}, fn x, {white, black, none} ->
        case Enum.at(board, y) do
          "O" ->
            {flood_fill(board, {x, y}, :white), black, none}
          "X" ->
            {white, flood_fill(board, {x, y}, :black), none}
          "." ->
            {white, black, flood_fill(board, {x, y}, :none)}
          _ ->
            {white, black, none}
        end
      end)
    end)
    %{white: white, black: black, none: none}
  end

  defp flood_fill(board, pos, owner) do
    case Enum.member?(board |> List.flatten(), ".") do
      false -> []
      true ->
        {x, y} = pos
        cond do
          x < 0 or y < 0 or x >= length(Enum.at(board, 0)) or y >= length(board) -> []
          Enum.at(board, y) |> String.at(x) == "." ->
            Enum.concat([pos], flood_fill(board, {x + 1, y}, owner) ++
                           flood_fill(board, {x - 1, y}, owner) ++
                           flood_fill(board, {x, y + 1}, owner) ++
                           flood_fill(board, {x, y - 1}, owner))
          true -> []
        end
    end
  end
end