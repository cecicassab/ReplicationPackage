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
    final_words = Enum.join(words, " ")

    {:ok, final_words}
  end

  defp chunk_to_words([h, t, u]) do
    hundreds =
      if h == 0 do
        ""
      else
        digit_to_word(h) <> " hundred "
      end

    tens =
      case {t, u} do
        {0, 0} -> ""
        {0, _} -> digit_to_word(u)
        {1, _} ->
          tens_to_word(t * 10 + u)
        _ ->
          digit_to_word(t) <> " " <> digit_to_word(u)
      end

    hundreds <> tens
  end

  defp chunk_to_words([h]) do
    digit_to_word(h)
  end

  defp digit_to_word(0) do "zero" end
  defp digit_to_word(1) do "one" end
  defp digit_to_word(2) do "two" end
  defp digit_to_word(3) do "three" end
  defp digit_to_word(4) do "four" end
  defp digit_to_word(5) do "five" end
  defp digit_to_word(6) do "six" end
  defp digit_to_word(7) do "seven" end
  defp digit_to_word(8) do "eight" end
  defp digit_to_word(9) do "nine" end

  defp tens_to_word(10) do "ten" end
  defp tens_to_word(11) do "eleven" end
  defp tens_to_word(12) do "twelve" end
  defp tens_to_word(13) do "thirteen" end
  defp tens_to_word(14) do "fourteen" end
  defp tens_to_word(15) do "fifteen" end
  defp tens_to_word(16) do "sixteen" end
  defp tens_to_word(17) do "seventeen" end
  defp tens_to_word(18) do "eighteen" end
  defp tens_to_word(19) do "nineteen" end
  defp tens_to_word(20) do "twenty" end
  defp tens_to_word(30) do "thirty" end
  defp tens_to_word(40) do "forty" end
  defp tens_to_word(50) do "fifty" end
  defp tens_to_word(60) do "sixty" end
  defp tens_to_word(70) do "seventy" end
  defp tens_to_word(80) do "eighty" end
  defp tens_to_word(90) do "ninety" end

  defp tens_to_word(n) do
    tens = div(n, 10) * 10
    digit = rem(n, 10)
    digit_to_word(tens) <> "-" <> digit_to_word(digit)
  end
end