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
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.reduce_while({[], [], []}, fn {row, y_index}, {white, black, none} ->
      Enum.reduce(String.to_charlist(row), {white, black, none}, fn char, {white, black, none} ->
        case char do
          ?O -> {:cont, {white, black, none}}
          ?I -> {:cont, {white, black, none}}
          _ ->
            case {x_index, y_index} do
              {x, y} -> {:halt, {:error, "Invalid character"}}
              _ -> {:cont, {white, black, none}}
            end
        end
      end)
    end)
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.reduce_while({[], [], []}, fn {row, y_index}, {white, black, none} ->
      Enum.reduce(String.to_charlist(row), {white, black, none}, fn char, {white, black, none} ->
        case char do
          ?O -> {:cont, {white, black, none}}
          ?I -> {:cont, {white, black, none}}
          _ ->
            {:halt, {:error, "Invalid character"}}
        end
      end)
    end)
  end
end