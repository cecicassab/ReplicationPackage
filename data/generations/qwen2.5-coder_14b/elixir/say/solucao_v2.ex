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
    |> Enum.chunk_every(3, 3, :pad)
    |> Enum.map(&Enum.reverse/1)
  end

  defp chunk_to_words([h | t]) when length(t) == 2 do
    [hundred_word(h), tens_word(t)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunk_to_words([h | t]) when length(t) == 1 do
    [hundred_word(h), ones_word(t)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunk_to_words([h | t]) when length(t) == 0 do
    ones_word(h)
  end

  defp hundred_word(0), do: ""
  defp hundred_word(1), do: "one hundred"
  defp hundred_word(2), do: "two hundred"
  defp hundred_word(3), do: "three hundred"
  defp hundred_word(4), do: "four hundred"
  defp hundred_word(5), do: "five hundred"
  defp hundred_word(6), do: "six hundred"
  defp hundred_word(7), do: "seven hundred"
  defp hundred_word(8), do: "eight hundred"
  defp hundred_word(9), do: "nine hundred"

  defp tens_word([0, 0]), do: ""
  defp tens_word([0, 1]), do: "ten"
  defp tens_word([0, 2]), do: "twenty"
  defp tens_word([0, 3]), do: "thirty"
  defp tens_word([0, 4]), do: "forty"
  defp tens_word([0, 5]), do: "fifty"
  defp tens_word([0, 6]), do: "sixty"
  defp tens_word([0, 7]), do: "seventy"
  defp tens_word([0, 8]), do: "eighty"
  defp tens_word([0, 9]), do: "ninety"
  defp tens_word([1, 0]), do: "ten"
  defp tens_word([1, 1]), do: "eleven"
  defp tens_word([1, 2]), do: "twelve"
  defp tens_word([1, 3]), do: "thirteen"
  defp tens_word([1, 4]), do: "fourteen"
  defp tens_word([1, 5]), do: "fifteen"
  defp tens_word([1, 6]), do: "sixteen"
  defp tens_word([1, 7]), do: "seventeen"
  defp tens_word([1, 8]), do: "eighteen"
  defp tens_word([1, 9]), do: "nineteen"
  defp tens_word([t, o]) when t > 1, do: [tens_word([t, 0]), ones_word(o)] |> Enum.filter(& &1) |> Enum.join("-")

  defp ones_word(0), do: ""
  defp ones_word(1), do: "one"
  defp ones_word(2), do: "two"
  defp ones_word(3), do: "three"
  defp ones_word(4), do: "four"
  defp ones_word(5), do: "five"
  defp ones_word(6), do: "six"
  defp ones_word(7), do: "seven"
  defp ones_word(8), do: "eight"
  defp ones_word(9), do: "nine"
end