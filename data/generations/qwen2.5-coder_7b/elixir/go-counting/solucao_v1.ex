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
      Enum.with_index(row)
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
      {white, black, none} ->
        {:ok, %{
          owner: :none,
          territory: none
        }}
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
    |> Enum.reduce_while({[], [], []}, fn {row, y_index}, {white, black, none} ->
      Enum.with_index(row)
      |> Enum.reduce_while({white, black, none}, fn {char, x_index}, {white, black, none} ->
        case char do
          "O" -> {:cont, {white ++ [{x_index, y_index}], black, none}}
          "I" -> {:cont, {white, black ++ [{x_index, y_index}], none}}
          " " ->
            if is_territory?(board, {x_index, y_index}, nil) do
              {:cont, {white, black, none ++ [{x_index, y_index}]}}
            else
              {:cont, {white, black, none}}
            end
          _ -> {:cont, {white, black, none}}
        end
      end)
    end)
    |> case do
      {white, black, none} ->
        %{
          white: white,
          black: black,
          none: none
        }
    end
  end

  defp is_territory?(board, pos, ignore) do
    board
    |> String.split("\n")
    |> Enum.with_index()
    |> Enum.any?(fn {row, y_index} ->
      Enum.any?(String.to_charlist(row), fn char ->
        {x_index, _} = Enum.find_index(String.to_charlist(row), fn c -> c == char end)
        {x_index, y_index} != pos and {x_index, y_index} != ignore and is_adjacent?(char, board, {x_index, y_index})
      end)
    end)
  end

  defp is_adjacent?(char, board, {x, y}) do
    directions = [{0, 1}, {1, 0}, {0, -1}, {-1, 0}]
    Enum.any?(directions, fn {dx, dy} ->
      {nx, ny} = {x + dx, y + dy}
      board
      |> String.split("\n")
      |> Enum.at(ny, "")
      |> String.at(nx, " ")
      |> case do
        "O" -> true
        "I" -> true
        " " -> true
        _ -> false
      end
    end)
  end
end