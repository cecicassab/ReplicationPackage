defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    {:ok, number_to_words(number)}
  end

  defp number_to_words(0), do: "zero"

  defp number_to_words(number) when number < 20 do
    Enum.at(~w(zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen), number)
  end

  defp number_to_words(number) when number < 100 do
    tens = Enum.at(~w(twenty thirty forty fifty sixty seventy eighty ninety), div(number, 10) - 2)
    units = rem(number, 10)
    if units == 0, do: tens, else: "#{tens}-#{number_to_words(units)}"
  end

  defp number_to_words(number) when number < 1000 do
    hundreds = number_to_words(div(number, 100))
    remainder = rem(number, 100)
    if remainder == 0, do: "#{hundreds} hundred", else: "#{hundreds} hundred #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000 do
    thousands = number_to_words(div(number, 1000))
    remainder = rem(number, 1000)
    if remainder == 0, do: "#{thousands} thousand", else: "#{thousands} thousand #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000_000 do
    millions = number_to_words(div(number, 1_000_000))
    remainder = rem(number, 1_000_000)
    if remainder == 0, do: "#{millions} million", else: "#{millions} million #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000_000_000 do
    billions = number_to_words(div(number, 1_000_000_000))
    remainder = rem(number, 1_000_000_000)
    if remainder == 0, do: "#{billions} billion", else: "#{billions} billion #{number_to_words(remainder)}"
  end
end