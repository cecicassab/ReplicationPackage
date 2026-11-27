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
    |> chunked(3)
    |> Enum.map(&chunk_to_words/1)
    |> Enum.filter(& &1)
    |> Enum.reverse()
    |> Enum.join(" ")
  end

  defp chunked(list, size) do
    Enum.chunk_every(list, size, size, :discard)
  end

  defp chunk_to_words([h, t, s]) do
    [single(s), ten(t), hundred(h)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunk_to_words([t, s]) do
    [ten(t), single(s)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunk_to_words([s]) do
    single(s)
  end

  defp single(0), do: ""
  defp single(1), do: "one"
  defp single(2), do: "two"
  defp single(3), do: "three"
  defp single(4), do: "four"
  defp single(5), do: "five"
  defp single(6), do: "six"
  defp single(7), do: "seven"
  defp single(8), do: "eight"
  defp single(9), do: "nine"

  defp ten(0), do: ""
  defp ten(1), do: "ten"
  defp ten(2), do: "twenty"
  defp ten(3), do: "thirty"
  defp ten(4), do: "forty"
  defp ten(5), do: "fifty"
  defp ten(6), do: "sixty"
  defp ten(7), do: "seventy"
  defp ten(8), do: "eighty"
  defp ten(9), do: "ninety"

  defp ten(10), do: "ten"
  defp ten(11), do: "eleven"
  defp ten(12), do: "twelve"
  defp ten(13), do: "thirteen"
  defp ten(14), do: "fourteen"
  defp ten(15), do: "fifteen"
  defp ten(16), do: "sixteen"
  defp ten(17), do: "seventeen"
  defp ten(18), do: "eighteen"
  defp ten(19), do: "nineteen"

  defp hundred(0), do: ""
  defp hundred(n), do: "#{single(n)} hundred"

  defp add_suffix(words, suffix) do
    if words == "" do
      ""
    else
      "#{words} #{suffix}"
    end
  end
end