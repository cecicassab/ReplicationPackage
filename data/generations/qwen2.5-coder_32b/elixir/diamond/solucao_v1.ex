defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter = <<letter::utf8>>
    n = letter_to_index(letter)
    diamond = for i <- 0..n, do: diamond_line(i, n)
    diamond ++ Enum.reverse(tl(diamond))
    |> Enum.join("\n")
  end

  defp letter_to_index(letter), do: letter |> String.to_charlist() |> hd() - ?A

  defp diamond_line(i, n) do
    spaces = String.duplicate(" ", n - i)
    letter = <<i + ?A::utf8>>
    if i == 0 do
      spaces <> letter <> spaces
    else
      spaces <> letter <> String.duplicate(" ", 2 * i - 1) <> letter <> spaces
    end
  end
end