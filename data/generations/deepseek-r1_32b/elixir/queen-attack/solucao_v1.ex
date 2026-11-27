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
    rows = Enum.map(7..0, fn row ->
      Enum.map(0..7, fn col ->
        if {col, row} == queens.white do
          'W'
        else if {col, row} == queens.black do
          'B'
        else
          '.'
        end
      end)
      |> Enum.join
    end)
    Enum.join(rows, "\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {w_col, w_row} = queens.white
    {b_col, b_row} = queens.black

    same_row = w_row == b_row
    same_col = w_col == b_col
    same_diagonal = abs(w_col - b_col) == abs(w_row - b_row)

    same_row || same_col || same_diagonal
  end
end