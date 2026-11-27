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
    |> chunked()
    |> Enum.map(&chunk_to_words/1)
    |> Enum.filter(& &1)
    |> Enum.reverse()
    |> Enum.join(" ")
  end

  defp chunked(digits) do
    digits
    |> Enum.chunk_every(3, 3, :pad)
    |> Enum.map(&Enum.reverse/1)
  end

  defp chunk_to_words([h, t, u]) do
    [unit(h), ten(t), hundred(u)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp unit(0), do: ""
  defp unit(1), do: "one"
  defp unit(2), do: "two"
  defp unit(3), do: "three"
  defp unit(4), do: "four"
  defp unit(5), do: "five"
  defp unit(6), do: "six"
  defp unit(7), do: "seven"
  defp unit(8), do: "eight"
  defp unit(9), do: "nine"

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
  defp hundred(n), do: "hundred #{unit(n)}"

  defp chunk_to_words([t, u]) do
    [ten(t), unit(u)]
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end

  defp chunk_to_words([h]) do
    unit(h)
  end

  defp chunk_to_words(chunk) do
    chunk
    |> Enum.reverse()
    |> Enum.map(&unit/1)
    |> Enum.filter(& &1)
    |> Enum.join(" ")
  end
end