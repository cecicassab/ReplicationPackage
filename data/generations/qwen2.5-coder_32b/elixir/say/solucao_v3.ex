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
    tens = Enum.at(~w(zero ten twenty thirty forty fifty sixty seventy eighty ninety), div(number, 10))
    units = rem(number, 10)
    if units == 0, do: tens, else: "#{tens}-#{number_to_words(units)}"
  end

  defp number_to_words(number) when number < 1000 do
    hundreds = div(number, 100)
    remainder = rem(number, 100)
    if remainder == 0, do: "#{number_to_words(hundreds)} hundred", else: "#{number_to_words(hundreds)} hundred #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000 do
    thousands = div(number, 1000)
    remainder = rem(number, 1000)
    if remainder == 0, do: "#{number_to_words(thousands)} thousand", else: "#{number_to_words(thousands)} thousand #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000_000 do
    millions = div(number, 1_000_000)
    remainder = rem(number, 1_000_000)
    if remainder == 0, do: "#{number_to_words(millions)} million", else: "#{number_to_words(millions)} million #{number_to_words(remainder)}"
  end

  defp number_to_words(number) when number < 1_000_000_000_000 do
    billions = div(number, 1_000_000_000)
    remainder = rem(number, 1_000_000_000)
    if remainder == 0, do: "#{number_to_words(billions)} billion", else: "#{number_to_words(billions)} billion #{number_to_words(remainder)}"
  end
end