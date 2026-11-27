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
    white = queens.white
    black = queens.black

    Enum.map(0..7, fn row ->
      Enum.map(0..7, fn col ->
        cond do
          {col, row} == white -> 'W'
          {col, row} == black -> 'B'
          true -> '.'
        end
      end)
      |> Enum.join()
    end)
    |> Enum.join("\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {x1, y1} = queens.white
    {x2, y2} = queens.black

    same_row = y1 == y2
    same_col = x1 == x2
    same_diagonal = abs(x1 - x2) == abs(y1 - y2)

    same_row || same_col || same_diagonal
  end
end