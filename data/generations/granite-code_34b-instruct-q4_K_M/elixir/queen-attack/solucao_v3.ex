defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    black = Keyword.get(opts, :black, {0, 0})
    white = Keyword.get(opts, :white, {0, 0})
    %Queens{black: black, white: white}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for y <- 0..7, x <- 0..7, into: %{}, do: {{x, y}, " "}
    board = Map.put(board, queens.black, "b")
    board = Map.put(board, queens.white, "w")
    Enum.map_join(0..7, "\n", fn y ->
      Enum.map_join(0..7, "", fn x ->
        Map.get(board, {x, y})
      end)
    end)
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    same_file = queens.black |> elem(0) == queens.white |> elem(0)
    same_rank = queens.black |> elem(1) == queens.white |> elem(1)
    same_diagonal =
      queens.black |> diagonal == queens.white |> diagonal

    same_file or same_rank or same_diagonal
  end

  defp diagonal({x, y}) do
    x - y
  end
end