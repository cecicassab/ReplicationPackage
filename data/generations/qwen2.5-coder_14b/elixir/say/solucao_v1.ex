defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> to_string()
    |> String.split(~r{(?=(?:\d{3})+$)}, include_captures: true)
    |> Enum.map(&translate_chunk/1)
    |> Enum.filter(& &1)
    |> Enum.join(" ")
    |> then(&{:ok, &1})
  end

  defp translate_chunk(chunk) do
    case String.length(chunk) do
      3 -> translate_hundreds(chunk)
      2 -> translate_tens(chunk)
      1 -> translate_units(chunk)
    end
  end

  defp translate_hundreds(chunk) do
    [hundreds, tens, units] = String.graphemes(chunk)
    hundreds = translate_units(hundreds)
    tens = translate_tens(tens <> units)
    if hundreds == "" do
      tens
    else
      "#{hundreds} hundred#{if tens == "", do: "", else: " " <> tens}"
    end
  end

  defp translate_tens("10"), do: "ten"
  defp translate_tens("11"), do: "eleven"
  defp translate_tens("12"), do: "twelve"
  defp translate_tens("13"), do: "thirteen"
  defp translate_tens("14"), do: "fourteen"
  defp translate_tens("15"), do: "fifteen"
  defp translate_tens("16"), do: "sixteen"
  defp translate_tens("17"), do: "seventeen"
  defp translate_tens("18"), do: "eighteen"
  defp translate_tens("19"), do: "nineteen"
  defp translate_tens(chunk) do
    [tens, units] = String.graphemes(chunk)
    tens = translate_tens_prefix(tens)
    units = translate_units(units)
    if tens == "" do
      units
    else
      "#{tens}#{if units == "", do: "", else: "-" <> units}"
    end
  end

  defp translate_tens_prefix("2"), do: "twenty"
  defp translate_tens_prefix("3"), do: "thirty"
  defp translate_tens_prefix("4"), do: "forty"
  defp translate_tens_prefix("5"), do: "fifty"
  defp translate_tens_prefix("6"), do: "sixty"
  defp translate_tens_prefix("7"), do: "seventy"
  defp translate_tens_prefix("8"), do: "eighty"
  defp translate_tens_prefix("9"), do: "ninety"
  defp translate_tens_prefix(_), do: ""

  defp translate_units("1"), do: "one"
  defp translate_units("2"), do: "two"
  defp translate_units("3"), do: "three"
  defp translate_units("4"), do: "four"
  defp translate_units("5"), do: "five"
  defp translate_units("6"), do: "six"
  defp translate_units("7"), do: "seven"
  defp translate_units("8"), do: "eight"
  defp translate_units("9"), do: "nine"
  defp translate_units(_), do: ""
end