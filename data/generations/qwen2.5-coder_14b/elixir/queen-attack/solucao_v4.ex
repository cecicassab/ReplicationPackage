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
    Enum.map(0..7, fn row ->
      Enum.map(0..7, fn col ->
        cond do
          {row, col} == queens.white -> "W"
          {row, col} == queens.black -> "B"
          true -> "."
        end
      end)
      |> Enum.join(" ")
    end)
    |> Enum.join("\n")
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