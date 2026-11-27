defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{
      white: {Keyword.get(opts, :white_x, 3), Keyword.get(opts, :white_y, 3)},
      black: {Keyword.get(opts, :black_x, 3), Keyword.get(opts, :black_y, 3)}
    }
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
            ?W
          else if {x, y} == queens.black do
            ?B
          else
            ?-
          end
        end)
        |> Enum.join()
      end)
      |> Enum.join("\n")

    " #{board}\n  a b c d e f g h"
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    queens.white == queens.black ||
      queens.white |> Keyword.get(:white_x) == queens.black |> Keyword.get(:black_x) ||
      queens.white |> Keyword.get(:white_y) == queens.black |> Keyword.get(:black_y) ||
      queens.white
      |> distance
      |> Enum.zip(queens.black |> distance)
      |> Enum.any?(fn {a, b} -> a == b end)
  end

  defp distance({white_x, white_y}) do
    [
      abs(white_x - 3),
      abs(white_y - 3),
      abs(white_x - 3 + white_y - 3),
      abs(white_x - 3 - white_y + 3)
    ]
  end
end