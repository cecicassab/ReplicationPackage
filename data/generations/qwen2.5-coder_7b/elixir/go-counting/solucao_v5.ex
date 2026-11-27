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
    |> Enum.map(&Enum.with_index/1)
    |> Enum.at(y)
    |> Enum.at(x)
    |> case do
      "O" -> {:error, "Invalid position"}
      "I" -> {:error, "Invalid position"}
      " " -> {:ok, %{owner: :none, territory: [pos]}}
      "W" -> {:ok, %{owner: :white, territory: [pos]}}
      "B" -> {:ok, %{owner: :black, territory: [pos]}}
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
    |> Enum.map(&Enum.with_index/1)
    |> Enum.reduce(%{white: [], black: [], none: []}, fn
      ["O", _], acc -> acc
      ["I", _], acc -> acc
      [" ", {y, x}], acc ->
        {:ok, territory} = territory(board, {x, y})
        {:ok, %{owner: owner, territory: territory}} = territory
        acc
        |> Map.update!(owner, fn list -> list ++ territory end)
      ["W", {y, x}], acc ->
        {:ok, territory} = territory(board, {x, y})
        {:ok, %{owner: owner, territory: territory}} = territory
        acc
        |> Map.update!(owner, fn list -> list ++ territory end)
      ["B", {y, x}], acc ->
        {:ok, territory} = territory(board, {x, y})
        {:ok, %{owner: owner, territory: territory}} = territory
        acc
        |> Map.update!(owner, fn list -> list ++ territory end)
    end)
  end
end