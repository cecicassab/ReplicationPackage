defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.graphemes()
    |> Enum.map(&String.to_integer/1)
    |> Enum.with_index()
    |> Enum.reduce([], &translate_digit/2)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.capitalize()
    |> (&{ :ok, &1 }).()
  end

  defp translate_digit(digit, index) do
    case index do
      0 -> translate_ones(digit)
      1 -> translate_tens(digit)
      2 -> translate_hundreds(digit)
      3 -> translate_thousands(digit)
      4 -> translate_millions(digit)
      5 -> translate_ Billions(digit)
      _ -> raise "Number out of range"
    end
  end

  defp translate_ones(digit) do
    case digit do
      0 -> "zero"
      1 -> "one"
      2 -> "two"
      3 -> "three"
      4 -> "four"
      5 -> "five"
      6 -> "six"
      7 -> "seven"
      8 -> "eight"
      9 -> "nine"
    end
  end

  defp translate_tens(digit) do
    case digit do
      2 -> "twenty"
      3 -> "thirty"
      4 -> "forty"
      5 -> "fifty"
      6 -> "sixty"
      7 -> "seventy"
      8 -> "eighty"
      9 -> "ninety"
    end
  end

  defp translate_hundreds(digit) do
    case digit do
      1 -> "one hundred"
    end
  end

  defp translate_thousands(digit) do
    case digit do
      1 -> "one thousand"
    end
  end

  defp translate_millions(digit) do
    case digit do
      1 -> "one million"
    end
  end

  defp translate_billions(digit) do
    case digit do
      1 -> "one billion"
    end
  end
end