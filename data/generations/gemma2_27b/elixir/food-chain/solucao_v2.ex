defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    Enum.reduce(start..stop, "", fn i, acc ->
      verse = verse(i)
      acc <> verse <> "\n"
    end)
  end

  defp verse(1) do
    "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
  end

  defp verse(i) do
    animals = ["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"]
    previous_animal = animals[i-2]
    current_animal = animals[i-1]
    reason = case i do
      2 -> "It wriggled and jiggled and tickled inside her."
      _ -> "She swallowed the #{previous_animal} to catch the #{current_animal}."
    end
    "I know an old lady who swallowed a #{current_animal}.\n#{reason}\n" <>
      Enum.reduce(1..(i-1), "", fn j, acc ->
        acc <> verse_tail(j, i)
      end) <>
      "I don't know why she swallowed the fly. Perhaps she'll die."
  end

  defp verse_tail(1, _i) do
    ""
  end

  defp verse_tail(j, i) do
    animals = ["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"]
    "She swallowed the #{Enum.at(animals, j-1)} to catch the #{Enum.at(animals, j-2)}.\n"
  end
end