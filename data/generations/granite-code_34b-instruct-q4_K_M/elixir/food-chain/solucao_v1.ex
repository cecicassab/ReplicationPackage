defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    Enum.map(start..stop, &verse/1)
    |> Enum.join("\n")
  end

  defp verse(1), do: "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die.\n"
  defp verse(n) do
    [
      "I know an old lady who swallowed a #{animal(n)}.\n",
      "#{line(n - 1)}",
      "She swallowed the #{animal(n)} to catch the #{animal(n - 1)}.\n",
      "#{line(n - 2)}",
      "She swallowed the #{animal(n - 1)} to catch the #{animal(n - 2)}.\n",
      "#{line(n - 3)}",
      "She swallowed the #{animal(n - 2)} to catch the fly.\n",
      "#{line(n - 4)}",
    ]
    |> Enum.join
  end

  defp animal(1), do: "fly"
  defp animal(2), do: "spider"
  defp animal(3), do: "bird"
  defp animal(4), do: "cat"
  defp animal(5), do: "dog"
  defp animal(6), do: "goat"
  defp animal(7), do: "cow"
  defp animal(8), do: "horse"

  defp line(1), do: "I don't know why she swallowed the fly. Perhaps she'll die.\n"
  defp line(2), do: "It wriggled and jiggled and tickled inside her.\n"
  defp line(3), do: "How absurd to swallow a bird!\n"
  defp line(4), do: "Imagine that, to swallow a cat!\n"
  defp line(5), do: "What a hog, to swallow a dog!\n"
  defp line(6), do: "Just opened her throat and swallowed a goat!\n"
  defp line(7), do: "I don't know how she swallowed a cow!\n"
  defp line(8), do: "She's dead, of course!\n"
end