defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_code = :binary.first(letter)
    max_width = 2 * (letter_code - ?A) + 1

    0..(max_width - 1)
    |> Enum.map(&build_row(&1, max_width))
    |> Enum.join("\n")
  end

  defp build_row(distance, max_width) do
    spaces = String.duplicate("·", div(max_width - distance - 1, 2))
    letter = <<:binary.first(spaces) + distance::utf8>>
    String.join([spaces, letter, letter, spaces], "")
  end
end