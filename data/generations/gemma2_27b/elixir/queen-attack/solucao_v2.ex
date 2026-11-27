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
      if {row, col} == queens.white, do: "W ", else if {row, col} == queens.black, do: "B ", else: ". "
    board <> "\n"
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {w_row, w_col} = queens.white
    {b_row, b_col} = queens.black

    w_row == b_row || w_col == b_col || abs(w_row - b_row) == abs(w_col - b_col)
  end
end