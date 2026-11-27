defmodule Queens do
  @type t :: %Queens{black: {integer, integer}, white: {integer, integer}}
  defstruct [:white, :black]

  @doc """
  Creates a new set of Queens
  """
  @spec new(Keyword.t()) :: Queens.t()
  def new(opts \\ []) do
    %Queens{white: opts[:white] || {0, 0}, black: opts[:black] || {7, 7}}
  end

  @doc """
  Gives a string representation of the board with
  white and black queen locations shown
  """
  @spec to_string(Queens.t()) :: String.t()
  def to_string(queens) do
    board = for row <- 0..7, col <- 0..7, into: "", do: "."
    board = String.replace(board, ".", "W", queens.white)
    board = String.replace(board, ".", "B", queens.black)
    board
  end

  @doc """
  Checks if the queens can attack each other
  """
  @spec can_attack?(Queens.t()) :: boolean
  def can_attack?(queens) do
    same_row?(queens) || same_col?(queens) || same_diagonal?(queens)
  end

  defp same_row?(%Queens{white: {w_row, _}, black: {b_row, _}}) do
    w_row == b_row
  end

  defp same_col?(%Queens{white: {_, w_col}, black: {_, b_col}}) do
    w_col == b_col
  end

  defp same_diagonal?(%Queens{white: {w_row, w_col}, black: {b_row, b_col}}) do
    abs(w_row - b_row) == abs(w_col - b_col)
  end

end