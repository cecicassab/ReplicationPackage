defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter = <<letter::utf8>>
    n = letter |> String.to_charlist() |> hd() - ?A
    0..n
    |> Enum.flat_map(&line(&1, n))
    |> Enum.join("\n")
  end

  defp line(i, n) do
    spaces = String.duplicate(" ", n - i)
    if i == 0 do
      spaces <> "A" <> spaces
    else
      letter = <<i + ?A::utf8>>
      spaces <> letter <> String.duplicate(" ", 2 * i - 1) <> letter <> spaces
    end
  end
end