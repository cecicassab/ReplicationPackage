defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.graphemes()
    |> Enum.map(&Map.get(&1, 1))
    |> Enum.chunk_every(3, 1, :discard)
    |> Enum.map(&handle_chunk/1)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.capitalize()
    |> (&{ :ok, &1 }).()
  end

  defp handle_chunk(chunk) do
    cond do
      Enum.count(chunk) == 3 -> handle_hundreds(chunk) <> " " <> handle_tens(Enum.at(chunk, 1), Enum.at(chunk, 2))
      Enum.count(chunk) == 2 -> handle_tens(Enum.at(chunk, 0), Enum.at(chunk, 1))
      Enum.count(chunk) == 1 -> handle_ones(Enum.at(chunk, 0))
    end
  end

  defp handle_hundreds(hundreds) do
    case hundreds do
      [_, _, "0"] -> ""
      [_, _, "1"] -> "one hundred "
      [_, _, "2"] -> "two hundred "
      [_, _, "3"] -> "three hundred "
      [_, _, "4"] -> "four hundred "
      [_, _, "5"] -> "five hundred "
      [_, _, "6"] -> "six hundred "
      [_, _, "7"] -> "seven hundred "
      [_, _, "8"] -> "eight hundred "
      [_, _, "9"] -> "nine hundred "
    end
  end

  defp handle_tens(tens, ones) do
    case tens do
      "0" -> handle_ones(ones)
      "1" -> handle_teens(ones)
      "2" -> "twenty " <> handle_ones(ones)
      "3" -> "thirty " <> handle_ones(ones)
      "4" -> "forty " <> handle_ones(ones)
      "5" -> "fifty " <> handle_ones(ones)
      "6" -> "sixty " <> handle_ones(ones)
      "7" -> "seventy " <> handle_ones(ones)
      "8" -> "eighty " <> handle_ones(ones)
      "9" -> "ninety " <> handle_ones(ones)
    end
  end

  defp handle_teens(ones) do
    case ones do
      "0" -> "ten"
      "1" -> "eleven"
      "2" -> "twelve"
      "3" -> "thirteen"
      "4" -> "fourteen"
      "5" -> "fifteen"
      "6" -> "sixteen"
      "7" -> "seventeen"
      "8" -> "eighteen"
      "9" -> "nineteen"
    end
  end

  defp handle_ones(ones) do
    case ones do
      "0" -> "zero"
      "1" -> "one"
      "2" -> "two"
      "3" -> "three"
      "4" -> "four"
      "5" -> "five"
      "6" -> "six"
      "7" -> "seven"
      "8" -> "eight"
      "9" -> "nine"
    end
  end
end