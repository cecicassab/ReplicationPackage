defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{
      white: opts[:white] || {0, 0},
      black: opts[:black] || {0, 0}
    }
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for row <- 0..7, column <- 0..7 do
      if {column, row} == queens.white do
        "W"
      elsif {column, row} == queens.black do
        "B"
      else
        "."
      end
    end
    Enum.join(Enum.map(board, &Enum.join/1), "\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {white_col, white_row} = queens.white
    {black_col, black_row} = queens.black

    white_col == black_col or
    white_row == black_row or
    abs(white_col - black_col) == abs(white_row - black_row)
  end
end