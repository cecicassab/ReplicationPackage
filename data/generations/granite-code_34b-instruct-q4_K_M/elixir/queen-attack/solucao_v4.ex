defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{white: {0, 0}, black: {7, 7}}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for y <- 0..7, x <- 0..7, into: %{}, do: {{x, y}, " "}

    board = Map.put(board, queens.white, "W")
    board = Map.put(board, queens.black, "B")

    Enum.map_join(0..7, "\n", fn y ->
      Enum.map_join(0..7, "", fn x ->
        Map.get(board, {x, y})
      end)
    end)
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {white_x, white_y} = queens.white
    {black_x, black_y} = queens.black
    white_x == black_x || white_y == black_y ||
      abs(white_x - black_x) == abs(white_y - black_y)
  end
end