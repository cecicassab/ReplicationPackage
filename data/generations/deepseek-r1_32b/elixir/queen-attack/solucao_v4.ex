defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    white = Keyword.get(opts, :white, {0, 0})
    black = Keyword.get(opts, :black, {0, 0})
    %Queens{white: white, black: black}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    grid = Enum.map(0..7, fn _ -> List.duplicate('.', 8) end)
    {wx, wy} = queens.white
    {bx, by} = queens.black

    grid = List.update_at(grid, wy, fn row -> List.replace_at(row, wx, 'W') end)
    grid = List.update_at(grid, by, fn row -> List.replace_at(row, bx, 'B') end)

    rows = Enum.map(grid, &Enum.join/1)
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
    same_diag = abs(wx - bx) == abs(wy - by)

    same_row || same_col || same_diag
  end
end