defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    {:ok, translate(number)}
  end

  defp translate(0) do
    "zero"
  end

  defp translate(number) do
    chunks = Enum.chunk_every(Integer.to_string(number) |> String.graphemes(), 3) |> Enum.reverse()
    chunks
    |> Enum.with_index()
    |> Enum.map(fn {chunk, index} ->
      translate_chunk(chunk, index)
    end)
    |> Enum.join(" ")
  end

  defp translate_chunk(chunk, index) do
    case chunk do
      ["0", "0", "0"] -> ""
      _ ->
        hundreds = translate_digit(chunk |> Enum.at(0))
        tens = translate_tens(chunk |> Enum.slice(1..1))
        ones = translate_digit(chunk |> Enum.at(2))

        case index do
          0 -> "#{hundreds} #{tens} #{ones}"
          1 -> "#{hundreds} #{tens} #{ones} thousand"
          2 -> "#{hundreds} #{tens} #{ones} million"
          3 -> "#{hundreds} #{tens} #{ones} billion"
          _ -> raise "Number too large"
        end
    end
  end

  defp translate_digit("0"), do: ""
  defp translate_digit("1"), do: "one"
  defp translate_digit("2"), do: "two"
  defp translate_digit("3"), do: "three"
  defp translate_digit("4"), do: "four"
  defp translate_digit("5"), do: "five"
  defp translate_digit("6"), do: "six"
  defp translate_digit("7"), do: "seven"
  defp translate_digit("8"), do: "eight"
  defp translate_digit("9"), do: "nine"

  defp translate_tens(["0", digit]), do: translate_digit(digit)
  defp translate_tens(["1", digit]), do: case digit do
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
  defp translate_tens([_, digit]), do:
    case digit do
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
  defp translate_tens(chunk) do
    hundreds = translate_digit(chunk |> Enum.at(0))
    tens = translate_digit(chunk |> Enum.at(1))
    "#{hundreds}#{tens}"
  end
end