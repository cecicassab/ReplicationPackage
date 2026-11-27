defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{white: Keyword.get(opts, :white, {0, 0}), black: Keyword.get(opts, :black, {7, 7})}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for row <- 0..7, col <- 0..7, into: "", do:
      if queens.white == {col, row}, do: "W",
         else if queens.black == {col, row}, do: "B",
              else: "."
    Enum.join(board, "")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {wc, wr} = queens.white
    {bc, br} = queens.black

    wc == bc || wr == br || abs(wc - bc) == abs(wr - br)
  end
end