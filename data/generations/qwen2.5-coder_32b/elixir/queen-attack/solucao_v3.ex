defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{
      white: Keyword.get(opts, :white, {0, 3}),
      black: Keyword.get(opts, :black, {7, 3})
    }
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for _ <- 1..8, do: :lists.duplicate(8, "_")
    board
    |> place_queen(queens.white, "W")
    |> place_queen(queens.black, "B")
    |> Enum.map(&Enum.join(&1, " "))
    |> Enum.join("\n")
  end

  defp place_queen(board, {row, col}, queen) do
    List.replace_at(board, row, List.replace_at(Enum.at(board, row), col, queen))
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(%Queens{white: {wx, wy}, black: {bx, by}}) do
    wx == bx or wy == by or abs(wx - bx) == abs(wy - by)
  end
end