defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    verses = [
      "fly",
      {"spider", "It wriggled and jiggled and tickled inside her."},
      {"bird", "How absurd to swallow a bird!"},
      {"cat", "Imagine that, to swallow a cat!"},
      {"dog", "What a hog, to swallow a dog!"},
      {"goat", "Just opened her throat and swallowed a goat!"},
      {"cow", "I don't know how she swallowed a cow!"},
      {"horse", "She's dead, of course!"}
    ]

    Enum.slice(verses, start - 1, stop - start + 1)
    |> Enum.map(&verse/1)
    |> Enum.join("\n\n")
  end

  defp verse({"horse", reason}), do: "I know an old lady who swallowed a horse.\n#{reason}"
  defp verse({"fly", _}), do: "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
  defp verse({animal, reason}) do
    [
      "I know an old lady who swallowed a #{animal}.",
      reason,
      Enum.map(1..(animal_index(animal) - 1), &swallowed_to_catch/1) |> Enum.join("\n"),
      "I don't know why she swallowed the fly. Perhaps she'll die."
    ]
    |> Enum.join("\n")
  end

  defp swallowed_to_catch(index) do
    case Enum.at(verses(), index) do
      {"spider", reason} -> "She swallowed the spider to catch the fly."
      {animal, _} -> "She swallowed the #{animal} to catch the #{Enum.at(verses(), index - 1) |> elem(0)}."
    end
  end

  defp animal_index(animal) do
    Enum.find_index(verses(), fn
      {^animal, _} -> true
      _ -> false
    end)
  end

  defp verses do
    [
      "fly",
      {"spider", "It wriggled and jiggled and tickled inside her."},
      {"bird", "How absurd to swallow a bird!"},
      {"cat", "Imagine that, to swallow a cat!"},
      {"dog", "What a hog, to swallow a dog!"},
      {"goat", "Just opened her throat and swallowed a goat!"},
      {"cow", "I don't know how she swallowed a cow!"},
      {"horse", "She's dead, of course!"}
    ]
  end
end