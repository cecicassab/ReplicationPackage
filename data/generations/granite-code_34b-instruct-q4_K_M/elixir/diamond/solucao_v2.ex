defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    first = ?A
    last = letter
    Enum.map(first..last, &build_line/1)
    |> Enum.reverse
    |> Enum.concat
    |> Enum.join("\n")
  end

  defp build_line(letter) do
    letter
    |> build_left(letter)
    |> Enum.reverse
    |> Enum.concat
    |> Enum.join
  end

  defp build_left(letter, last) do
    Enum.map(0..(last - ?A), fn(x) ->
      if x == (last - letter) do
        letter
      else
        " "
      end
    end)
  end
end