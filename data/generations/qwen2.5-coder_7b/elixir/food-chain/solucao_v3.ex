defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    Enum.map(start..stop, &verse/1)
    |> Enum.join("\n")
  end

  defp verse(n) do
    [
      "I know an old lady who swallowed a #{animal(n)}.",
      reason(n),
      Enum.map(1..n, &chained_verse/1)
      |> Enum.join("\n"),
      "I don't know why she swallowed the fly. Perhaps she'll die."
    ]
    |> Enum.join("\n")
  end

  defp animal(n) when n == 1, do: "fly"
  defp animal(n) when n == 2, do: "spider"
  defp animal(n) when n == 3, do: "bird"
  defp animal(n) when n == 4, do: "cat"
  defp animal(n) when n == 5, do: "dog"
  defp animal(n) when n == 6, do: "goat"
  defp animal(n) when n == 7, do: "cow"
  defp animal(n) when n == 8, do: "horse"

  defp reason(2), do: "It wriggled and jiggled and tickled inside her."
  defp reason(3), do: "How absurd to swallow a bird!"
  defp reason(4), do: "Imagine that, to swallow a cat!"
  defp reason(5), do: "What a hog, to swallow a dog!"
  defp reason(6), do: "Just opened her throat and swallowed a goat!"
  defp reason(7), do: "I don't know how she swallowed a cow!"
  defp reason(_), do: ""

  defp chained_verse(n) do
    "She swallowed the #{animal(n)} to catch the #{animal(n-1)}#{if n > 2, do: " that #{reason(n-1)}", else: ""}."
  end
end