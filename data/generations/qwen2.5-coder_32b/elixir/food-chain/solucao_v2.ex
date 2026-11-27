defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    verses(start..stop)
    |> Enum.join("\n\n")
  end

  defp verses(range) do
    range
    |> Enum.map(&verse/1)
  end

  defp verse(1), do: "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die."

  defp verse(2), do: "I know an old lady who swallowed a spider.\nIt wriggled and jiggled and tickled inside her.\n" <> catch_phrase(1)

  defp verse(3), do: "I know an old lady who swallowed a bird.\nHow absurd to swallow a bird!\n" <> catch_phrase(2)

  defp verse(4), do: "I know an old lady who swallowed a cat.\nImagine that, to swallow a cat!\n" <> catch_phrase(3)

  defp verse(5), do: "I know an old lady who swallowed a dog.\nWhat a hog, to swallow a dog!\n" <> catch_phrase(4)

  defp verse(6), do: "I know an old lady who swallowed a goat.\nJust opened her throat and swallowed a goat!\n" <> catch_phrase(5)

  defp verse(7), do: "I know an old lady who swallowed a cow.\nI don't know how she swallowed a cow!\n" <> catch_phrase(6)

  defp verse(8), do: "I know an old lady who swallowed a horse.\nShe's dead, of course!"

  defp catch_phrase(1), do: "She swallowed the fly. Perhaps she'll die."

  defp catch_phrase(n) do
    "She swallowed the #{animal(n)} to catch the #{animal(n-1)}" <> extra_detail(n-1) <> ".\n" <> catch_phrase(n-1)
  end

  defp animal(1), do: "fly"
  defp animal(2), do: "spider"
  defp animal(3), do: "bird"
  defp animal(4), do: "cat"
  defp animal(5), do: "dog"
  defp animal(6), do: "goat"

  defp extra_detail(2), do: " that wriggled and jiggled and tickled inside her"
  defp extra_detail(_), do: ""
end