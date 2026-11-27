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
    |> Enum.map(&String.to_integer/1)
    |> Enum.reduce({[], []}, fn digit, {acc, words} ->
      {new_acc, new_words} = translate_digit(digit, acc, words)
      {new_acc, new_words}
    end)
    |> elem(1)
    |> Enum.join(" ")
    |> String.downcase()
    |> String.replace("  ", " ")
    |> String.trim()
    |> String.capitalize()
    |> { :ok, _ }
  end

  defp translate_digit(0, acc, words), do: {acc, words}
  defp translate_digit(1, acc, words), do: {acc, ["one" | words]}
  defp translate_digit(2, acc, words), do: {acc, ["two" | words]}
  defp translate_digit(3, acc, words), do: {acc, ["three" | words]}
  defp translate_digit(4, acc, words), do: {acc, ["four" | words]}
  defp translate_digit(5, acc, words), do: {acc, ["five" | words]}
  defp translate_digit(6, acc, words), do: {acc, ["six" | words]}
  defp translate_digit(7, acc, words), do: {acc, ["seven" | words]}
  defp translate_digit(8, acc, words), do: {acc, ["eight" | words]}
  defp translate_digit(9, acc, words), do: {acc, ["nine" | words]}
end