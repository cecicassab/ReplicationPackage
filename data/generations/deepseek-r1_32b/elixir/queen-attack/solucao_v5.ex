defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    white = Keyword.get(opts, :white)
    black = Keyword.get(opts, :black)
    %Queens{white: white, black: black}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    rows = for y in 0..7 do
      row = for x in 0..7 do
        if {x, y} == queens.white do
          'W'
        else if {x, y} == queens.black do
          'B'
        else
          ' '
        end
      end
      Enum.join(row)
    end
    Enum.join(rows, "\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {wx, wy} = queens.white
    {bx, by} = queens.black

    same_row = wy == by
    same_col = wx == bx
    same_diagonal = abs(wx - bx) == abs(wy - by)

    same_row || same_col || same_diagonal
  end
end