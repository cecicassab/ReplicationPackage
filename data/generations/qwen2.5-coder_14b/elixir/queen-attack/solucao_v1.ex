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
    board = for _ <- 1..8, do: String.duplicate(" .", 8) <> "\n"
    white = Tuple.to_list(queens.white)
    black = Tuple.to_list(queens.black)

    board
    |> String.replace_at(Enum.at(white, 0) * 3 + Enum.at(white, 1) * 17, " W")
    |> String.replace_at(Enum.at(black, 0) * 3 + Enum.at(black, 1) * 17, " B")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {wx, wy} = queens.white
    {bx, by} = queens.black

    wx == bx or wy == by or abs(wx - bx) == abs(wy - by)
  end
end