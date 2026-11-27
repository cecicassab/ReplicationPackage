defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{white: {0, 0}, black: {0, 0}}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board =
      Enum.map(0..7, fn y ->
        Enum.map(0..7, fn x ->
          if {x, y} == queens.white do
            "W"
          else if {x, y} == queens.black do
            "B"
          else
            "_"
          end
        end)
      end)

    Enum.map(board, &Enum.join/1)
    |> Enum.join("\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    white = queens.white
    black = queens.black

    white_x = white |> elem(0)
    white_y = white |> elem(1)

    black_x = black |> elem(0)
    black_y = black |> elem(1)

    white_x == black_x || white_y == black_y ||
      abs(white_x - black_x) == abs(white_y - black_y)
  end
end