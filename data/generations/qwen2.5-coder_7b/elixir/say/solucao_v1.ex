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
      {new_acc, new_words} = process_digit(digit, acc, words)
      {new_acc, new_words}
    end)
    |> Enum.reverse()
    |> Enum.join(" ")
    |> String.trim()
    |> { :ok, &1 }
  end

  defp process_digit(digit, acc, words) do
    case digit do
      0 -> {acc, words}
      1 -> {acc, ["one" | words]}
      2 -> {acc, ["two" | words]}
      3 -> {acc, ["three" | words]}
      4 -> {acc, ["four" | words]}
      5 -> {acc, ["five" | words]}
      6 -> {acc, ["six" | words]}
      7 -> {acc, ["seven" | words]}
      8 -> {acc, ["eight" | words]}
      9 -> {acc, ["nine" | words]}
    end
  end
end