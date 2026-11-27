defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    {:ok, number_to_words(number)}
  end

  defp number_to_words(0), do: "zero"

  defp number_to_words(number) do
    number
    |> Integer.digits()
    |> Enum.reverse()
    |> chunked()
    |> Enum.map(&chunk_to_words/1)
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunked(digits) do
    digits
    |> Enum.chunk_every(3)
    |> Enum.map(&Enum.reverse/1)
  end

  defp chunk_to_words([h, t, u]) when h > 0 do
    "#{unit_to_word(h)} hundred #{tens_to_words(t, u)}"
  end

  defp chunk_to_words([t, u]) do
    "#{tens_to_words(t, u)}"
  end

  defp chunk_to_words([u]) do
    "#{unit_to_word(u)}"
  end

  defp tens_to_words(1, u) do
    teens_to_word(u)
  end

  defp tens_to_words(t, u) do
    "#{tens_to_word(t)} #{unit_to_word(u)}"
  end

  defp unit_to_word(0), do: ""
  defp unit_to_word(1), do: "one"
  defp unit_to_word(2), do: "two"
  defp unit_to_word(3), do: "three"
  defp unit_to_word(4), do: "four"
  defp unit_to_word(5), do: "five"
  defp unit_to_word(6), do: "six"
  defp unit_to_word(7), do: "seven"
  defp unit_to_word(8), do: "eight"
  defp unit_to_word(9), do: "nine"

  defp tens_to_word(2), do: "twenty"
  defp tens_to_word(3), do: "thirty"
  defp tens_to_word(4), do: "forty"
  defp tens_to_word(5), do: "fifty"
  defp tens_to_word(6), do: "sixty"
  defp tens_to_word(7), do: "seventy"
  defp tens_to_word(8), do: "eighty"
  defp tens_to_word(9), do: "ninety"

  defp teens_to_word(0), do: "ten"
  defp teens_to_word(1), do: "eleven"
  defp teens_to_word(2), do: "twelve"
  defp teens_to_word(3), do: "thirteen"
  defp teens_to_word(4), do: "fourteen"
  defp teens_to_word(5), do: "fifteen"
  defp teens_to_word(6), do: "sixteen"
  defp teens_to_word(7), do: "seventeen"
  defp teens_to_word(8), do: "eighteen"
  defp teens_to_word(9), do: "nineteen"
end