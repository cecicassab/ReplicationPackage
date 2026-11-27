defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{
      white: Keyword.get(opts, :white, {0, 0}),
      black: Keyword.get(opts, :black, {0, 0})
    }
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for row <- 0..7, column <- 0..7 do
      if {row, column} == queens.white do
        "W"
      elsif {row, column} == queens.black do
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
    {white_row, white_column} = queens.white
    {black_row, black_column} = queens.black

    white_row == black_row or
      white_column == black_column or
      abs(white_row - black_row) == abs(white_column - black_column)
  end
end