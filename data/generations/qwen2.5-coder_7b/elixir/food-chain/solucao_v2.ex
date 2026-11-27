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

  defp animal(1), do: "fly"
  defp animal(2), do: "spider"
  defp animal(3), do: "bird"
  defp animal(4), do: "cat"
  defp animal(5), do: "dog"
  defp animal(6), do: "goat"
  defp animal(7), do: "cow"
  defp animal(8), do: "horse"

  defp reason(1), do: "I don't know why she swallowed the fly. Perhaps she'll die."
  defp reason(2), do: "It wriggled and jiggled and tickled inside her."
  defp reason(3), do: "How absurd to swallow a bird!"
  defp reason(4), do: "Imagine that, to swallow a cat!"
  defp reason(5), do: "What a hog, to swallow a dog!"
  defp reason(6), do: "Just opened her throat and swallowed a goat!"
  defp reason(7), do: "I don't know how she swallowed a cow!"
  defp reason(8), do: "She's dead, of course!"

  defp chained_verse(n) do
    "She swallowed the #{animal(n)} to catch the #{animal(n-1)}."
  end
end