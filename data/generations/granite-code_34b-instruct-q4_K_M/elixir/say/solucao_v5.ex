defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.graphemes()
    |> Enum.map(&to_word/1)
    |> Enum.chunk_every(3, 1, :discard)
    |> Enum.map(&Enum.join(&1, "-"))
    |> Enum.reverse()
    |> Enum.map(&to_string/1)
    |> Enum.join(" ")
    |> String.capitalize()
    |> (&{ :ok, &1 }).()
  end

  defp to_word("0"), do: "zero"
  defp to_word("1"), do: "one"
  defp to_word("2"), do: "two"
  defp to_word("3"), do: "three"
  defp to_word("4"), do: "four"
  defp to_word("5"), do: "five"
  defp to_word("6"), do: "six"
  defp to_word("7"), do: "seven"
  defp to_word("8"), do: "eight"
  defp to_word("9"), do: "nine"
  defp to_word("10"), do: "ten"
  defp to_word("11"), do: "eleven"
  defp to_word("12"), do: "twelve"
  defp to_word("13"), do: "thirteen"
  defp to_word("14"), do: "fourteen"
  defp to_word("15"), do: "fifteen"
  defp to_word("16"), do: "sixteen"
  defp to_word("17"), do: "seventeen"
  defp to_word("18"), do: "eighteen"
  defp to_word("19"), do: "nineteen"
  defp to_word("20"), do: "twenty"
  defp to_word("30"), do: "thirty"
  defp to_word("40"), do: "forty"
  defp to_word("50"), do: "fifty"
  defp to_word("60"), do: "sixty"
  defp to_word("70"), do: "seventy"
  defp to_word("80"), do: "eighty"
  defp to_word("90"), do: "ninety"
  defp to_word(x) when x in ["2", "3", "4", "5", "6", "7", "8", "9"] do
    x <> "0"
  end
end