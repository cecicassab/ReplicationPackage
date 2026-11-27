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
    |> Enum.chunk_every(3)
    |> Enum.map(&translate_chunk/1)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.trim()
    |> { :ok, &1 }
  end

  defp translate_chunk(chunk) do
    {hundreds, tens, units} = Enum.split(chunk, 3)
    parts = []

    if hundreds != "0" do
      parts = ["#{translate_digit(hundreds)} hundred"]
    end

    if tens == "1" do
      parts = parts ++ ["#{translate_teen(Enum.at(chunk, 2))}"]
    else
      if tens != "0" do
        parts = parts ++ ["#{translate_tens(tens)}"]
      end
      if units != "0" do
        parts = parts ++ ["#{translate_digit(units)}"]
      end
    end

    Enum.join(parts, " ")
  end

  defp translate_digit(digit) do
    case digit do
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

  defp translate_tens(tens) do
    case tens do
      "2" -> "twenty"
      "3" -> "thirty"
      "4" -> "forty"
      "5" -> "fifty"
      "6" -> "sixty"
      "7" -> "seventy"
      "8" -> "eighty"
      "9" -> "ninety"
    end
  end

  defp translate_teen(units) do
    case units do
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
end