defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    if number < 0 do
      {:error, "Number must be non-negative"}
    else
      number_to_words(number)
    end
  end

  defp number_to_words(0) do
    {:ok, "zero"}
  end

  defp number_to_words(number) do
    chunks = Enum.chunk_every(Integer.digits(number), 3) |> Enum.reverse()
    words = Enum.map(chunks, &chunk_to_words/1)

    {:ok, Enum.join(words, " ") |> String.trim()}
  end

  defp chunk_to_words([h, t, u]) do
    hundreds =
      if h == 0 do
        ""
      else
        "#{digit_to_word(h)} hundred "
      end

    tens =
      case {t, u} do
        {0, 0} -> ""
        {0, _} -> digit_to_word(u)
        {1, _} -> teen_to_word(t * 10 + u)
        _ -> "#{tens_to_word(t)} #{digit_to_word(u)}"
      end

    hundreds <> tens
  end

  defp chunk_to_words([h]) do
    digit_to_word(h)
  end

  defp digit_to_word(0), do: ""
  defp digit_to_word(1), do: "one"
  defp digit_to_word(2), do: "two"
  defp digit_to_word(3), do: "three"
  defp digit_to_word(4), do: "four"
  defp digit_to_word(5), do: "five"
  defp digit_to_word(6), do: "six"
  defp digit_to_word(7), do: "seven"
  defp digit_to_word(8), do: "eight"
  defp digit_to_word(9), do: "nine"

  defp teen_to_word(10), do: "ten"
  defp teen_to_word(11), do: "eleven"
  defp teen_to_word(12), do: "twelve"
  defp teen_to_word(13), do: "thirteen"
  defp teen_to_word(14), do: "fourteen"
  defp teen_to_word(15), do: "fifteen"
  defp teen_to_word(16), do: "sixteen"
  defp teen_to_word(17), do: "seventeen"
  defp teen_to_word(18), do: "eighteen"
  defp teen_to_word(19), do: "nineteen"

  defp tens_to_word(2), do: "twenty"
  defp tens_to_word(3), do: "thirty"
  defp tens_to_word(4), do: "forty"
  defp tens_to_word(5), do: "fifty"
  defp tens_to_word(6), do: "sixty"
  defp tens_to_word(7), do: "seventy"
  defp tens_to_word(8), do: "eighty"
  defp tens_to_word(9), do: "ninety"
end