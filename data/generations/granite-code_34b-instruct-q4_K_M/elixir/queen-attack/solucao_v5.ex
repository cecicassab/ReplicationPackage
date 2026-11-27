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
      Enum.map(0..7, fn _ ->
        Enum.map(0..7, fn _ ->
          case {queens.white, queens.black} do
            {{x, y}, {a, b}} ->
              if x == a and y == b do
                "x"
              else if x == a or y == b do
                "o"
              else
                "-"
              end
            _ ->
              "-"
          end
        end)
      end)

    Enum.map(board, fn row -> Enum.join(row, " ") end)
    |> Enum.join("\n")
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    {x, y} = queens.white
    {a, b} = queens.black

    x == a or y == b or abs(x - a) == abs(y - b)
  end
end