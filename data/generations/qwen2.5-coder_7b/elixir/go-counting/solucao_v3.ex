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
      row
      |> String.graphemes()
      |> Enum.with_index()
      |> Enum.reduce_while({white, black, none}, fn {char, x_index}, {white, black, none} ->
        if {x_index, y_index} == pos do
          {:halt, {white, black, none}}
        else
          case char do
            "O" -> {:cont, {white, black, none}}
            "I" -> {:cont, {white, black, none}}
            " " ->
              if is_territory?(board, {x_index, y_index}, {x, y}) do
                {:cont, {white, black, none ++ [{x_index, y_index}]}}
              else
                {:cont, {white, black, none}}
              end
            _ -> {:cont, {white, black, none}}
          end
        end
      end)
    end)
    |> case do
      {[], [], []} -> {:error, "Invalid position"}
      {[], [], territory} -> {:ok, %{owner: :none, territory: territory}}
      {white, [], territory} -> {:ok, %{owner: :white, territory: territory}}
      {[], black, territory} -> {:ok, %{owner: :black, territory: territory}}
    end
  end

  @doc """
  Return all white, black and neutral territories
  """
  @spec territories(board :: String.t()) :: territories
  def territories(board) do
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.reduce_while(%{white: [], black: [], none: []}, fn {row, y_index}, acc ->
      row
      |> String.graphemes()
      |> Enum.with_index()
      |> Enum.reduce_while(acc, fn {char, x_index}, acc ->
        case char do
          "O" -> {:cont, acc}
          "I" -> {:cont, acc}
          " " ->
            if is_territory?(board, {x_index, y_index}, nil) do
              {:cont, %{acc | none: acc.none ++ [{x_index, y_index}]}}
            else
              {:cont, acc}
            end
          _ -> {:cont, acc}
        end
      end)
    end)
  end

  defp is_territory?(board, pos, start_pos) do
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.reduce_while({[], [], []}, fn {row, y_index}, {white, black, none} ->
      row
      |> String.graphemes()
      |> Enum.with_index()
      |> Enum.reduce_while({white, black, none}, fn {char, x_index}, {white, black, none} ->
        if {x_index, y_index} == pos do
          {:halt, {white, black, none}}
        else
          case char do
            "O" -> {:cont, {white, black, none}}
            "I" -> {:cont, {white, black, none}}
            " " ->
              if is_adjacent?(start_pos, {x_index, y_index}) do
                {:cont, {white, black, none ++ [{x_index, y_index}]}}
              else
                {:cont, {white, black, none}}
              end
            _ -> {:cont, {white, black, none}}
          end
        end
      end)
    end)
    |> case do
      {[], [], []} -> false
      {[], [], territory} -> true
      {white, [], territory} -> true
      {[], black, territory} -> true
    end
  end

  defp is_adjacent?({x1, y1}, {x2, y2}) do
    abs(x1 - x2) + abs(y1 - y2) == 1
  end
end