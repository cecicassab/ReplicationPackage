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
    ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
     "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    |> Enum.at(number)
  end

  defp number_to_words(number) when number < 100 do
    tens = div(number, 10)
    ones = rem(number, 10)
    tens_words = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    ones_words = number_to_words(ones)
    if ones == 0 do
      Enum.at(tens_words, tens)
    else
      "#{Enum.at(tens_words, tens)}-#{ones_words}"
    end
  end

  defp number_to_words(number) when number < 1000 do
    hundreds = div(number, 100)
    remainder = rem(number, 100)
    hundreds_words = number_to_words(hundreds)
    if remainder == 0 do
      "#{hundreds_words} hundred"
    else
      "#{hundreds_words} hundred #{number_to_words(remainder)}"
    end
  end

  defp number_to_words(number) when number < 1_000_000 do
    thousands = div(number, 1000)
    remainder = rem(number, 1000)
    thousands_words = number_to_words(thousands)
    if remainder == 0 do
      "#{thousands_words} thousand"
    else
      "#{thousands_words} thousand #{number_to_words(remainder)}"
    end
  end

  defp number_to_words(number) when number < 1_000_000_000 do
    millions = div(number, 1_000_000)
    remainder = rem(number, 1_000_000)
    millions_words = number_to_words(millions)
    if remainder == 0 do
      "#{millions_words} million"
    else
      "#{millions_words} million #{number_to_words(remainder)}"
    end
  end

  defp number_to_words(number) when number < 1_000_000_000_000 do
    billions = div(number, 1_000_000_000)
    remainder = rem(number, 1_000_000_000)
    billions_words = number_to_words(billions)
    if remainder == 0 do
      "#{billions_words} billion"
    else
      "#{billions_words} billion #{number_to_words(remainder)}"
    end
  end
end