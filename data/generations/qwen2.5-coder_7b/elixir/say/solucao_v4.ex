defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.split("")
    |> Enum.reverse()
    |> Enum.map(&String.to_integer/1)
    |> Enum.chunk_every(3)
    |> Enum.map(&translate_chunk/1)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.trim()
    |> String.downcase()
    |> String.capitalize()
    |> { :ok, &1 }
  end

  defp translate_chunk([h, t, u]) do
    hundreds = if h > 0, do: "#{translate_single(h)} hundred", else: ""
    tens = if t > 1, do: translate_tens(t), else: ""
    units = if u > 0, do: translate_single(u), else: ""
    [hundreds, tens, units]
    |> Enum.filter(& &1 != "")
    |> Enum.join(" ")
  end

  defp translate_chunk([t, u]) do
    tens = translate_tens(t)
    units = if u > 0, do: translate_single(u), else: ""
    [tens, units]
    |> Enum.filter(& &1 != "")
    |> Enum.join(" ")
  end

  defp translate_chunk([u]) do
    translate_single(u)
  end

  defp translate_single(0), do: "zero"
  defp translate_single(1), do: "one"
  defp translate_single(2), do: "two"
  defp translate_single(3), do: "three"
  defp translate_single(4), do: "four"
  defp translate_single(5), do: "five"
  defp translate_single(6), do: "six"
  defp translate_single(7), do: "seven"
  defp translate_single(8), do: "eight"
  defp translate_single(9), do: "nine"

  defp translate_tens(1), do: "ten"
  defp translate_tens(2), do: "twenty"
  defp translate_tens(3), do: "thirty"
  defp translate_tens(4), do: "forty"
  defp translate_tens(5), do: "fifty"
  defp translate_tens(6), do: "sixty"
  defp translate_tens(7), do: "seventy"
  defp translate_tens(8), do: "eighty"
  defp translate_tens(9), do: "ninety"

  defp translate_teen(10), do: "ten"
  defp translate_teen(11), do: "eleven"
  defp translate_teen(12), do: "twelve"
  defp translate_teen(13), do: "thirteen"
  defp translate_teen(14), do: "fourteen"
  defp translate_teen(15), do: "fifteen"
  defp translate_teen(16), do: "sixteen"
  defp translate_teen(17), do: "seventeen"
  defp translate_teen(18), do: "eighteen"
  defp translate_teen(19), do: "nineteen"
end