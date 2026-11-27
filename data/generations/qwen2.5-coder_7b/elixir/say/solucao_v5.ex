defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.split("", trim: true)
    |> Enum.reverse()
    |> Enum.map(&String.to_integer/1)
    |> Enum.chunk_every(3)
    |> Enum.map(&translate_chunk/1)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.trim()
    |> String.downcase()
    |> String.capitalize()
  end

  defp translate_chunk([h, t, u]) do
    hundreds = translate_number(h, "hundred")
    tens = translate_tens(t, u)
    {atom, words} = Enum.filter([hundreds, tens], fn {_, _} -> not is_nil({_, _}) end) |> Enum.at(0)
    {atom, words <> " " <> Enum.at(Enum.filter([hundreds, tens], fn {_, _} -> not is_nil({_, _}) end), 1) |> elem(1)}
  end

  defp translate_chunk([t, u]) do
    translate_tens(t, u)
  end

  defp translate_chunk([h]) do
    translate_number(h, "")
  end

  defp translate_tens(t, u) do
    case {t, u} do
      {0, _} -> nil
      {1, _} -> translate_number(u, "teen")
      {2, _} -> translate_number(u, "twenty")
      {3, _} -> translate_number(u, "thirty")
      {4, _} -> translate_number(u, "forty")
      {5, _} -> translate_number(u, "fifty")
      {6, _} -> translate_number(u, "sixty")
      {7, _} -> translate_number(u, "seventy")
      {8, _} -> translate_number(u, "eighty")
      {9, _} -> translate_number(u, "ninety")
    end
  end

  defp translate_number(0, _), do: nil
  defp translate_number(1, _), do: {:one, "one"}
  defp translate_number(2, _), do: {:two, "two"}
  defp translate_number(3, _), do: {:three, "three"}
  defp translate_number(4, _), do: {:four, "four"}
  defp translate_number(5, _), do: {:five, "five"}
  defp translate_number(6, _), do: {:six, "six"}
  defp translate_number(7, _), do: {:seven, "seven"}
  defp translate_number(8, _), do: {:eight, "eight"}
  defp translate_number(9, _), do: {:nine, "nine"}
  defp translate_number(10, _), do: {:ten, "ten"}
  defp translate_number(11, _), do: {:eleven, "eleven"}
  defp translate_number(12, _), do: {:twelve, "twelve"}
  defp translate_number(13, _), do: {:thirteen, "thirteen"}
  defp translate_number(14, _), do: {:fourteen, "fourteen"}
  defp translate_number(15, _), do: {:fifteen, "fifteen"}
  defp translate_number(16, _), do: {:sixteen, "sixteen"}
  defp translate_number(17, _), do: {:seventeen, "seventeen"}
  defp translate_number(18, _), do: {:eighteen, "eighteen"}
  defp translate_number(19, _), do: {:nineteen, "nineteen"}
end