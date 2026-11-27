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

  defp verse(1), do: [
    "I know an old lady who swallowed a fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(2), do: [
    "I know an old lady who swallowed a spider.",
    "It wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(3), do: [
    "I know an old lady who swallowed a bird.",
    "How absurd to swallow a bird!",
    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(4), do: [
    "I know an old lady who swallowed a cat.",
    "Imagine that, to swallow a cat!",
    "She swallowed the cat to catch the bird.",
    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(5), do: [
    "I know an old lady who swallowed a dog.",
    "What a hog, to swallow a dog!",
    "She swallowed the dog to catch the cat.",
    "She swallowed the cat to catch the bird.",
    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(6), do: [
    "I know an old lady who swallowed a goat.",
    "Just opened her throat and swallowed a goat!",
    "She swallowed the goat to catch the dog.",
    "She swallowed the dog to catch the cat.",
    "She swallowed the cat to catch the bird.",
    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(7), do: [
    "I know an old lady who swallowed a cow.",
    "I don't know how she swallowed a cow!",
    "She swallowed the cow to catch the goat.",
    "She swallowed the goat to catch the dog.",
    "She swallowed the dog to catch the cat.",
    "She swallowed the cat to catch the bird.",
    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
    "She swallowed the spider to catch the fly.",
    "I don't know why she swallowed the fly. Perhaps she'll die."
  ]

  defp verse(8), do: [
    "I know an old lady who swallowed a horse.",
    "She's dead, of course!"
  ]
end