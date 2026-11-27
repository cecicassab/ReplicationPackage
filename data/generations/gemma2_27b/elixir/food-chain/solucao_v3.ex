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

  defp verse(i) when i > 1 do
    animals = ["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"]
    previous_animal = animals[i-2]
    current_animal = animals[i-1]
    verse = "I know an old lady who swallowed a #{current_animal}.\n"
    verse <> "How absurd to swallow a #{current_animal}!\n"
    verse <> "She swallowed the #{current_animal} to catch the #{previous_animal} that #{action(previous_animal)} inside her.\n" <>
    Enum.reduce(1..i-2, verse, fn j, acc ->
      previous_animal = animals[j-1]
      acc <> "She swallowed the #{previous_animal} to catch the #{animals[j-2]} that #{action(animals[j-2])} inside her.\n"
    end) <>
    "I don't know why she swallowed the fly. Perhaps she'll die."
  end

  defp action(animal) do
    case animal do
      "spider" -> "wriggled and jiggled and tickled"
      _ -> "swallowed"
    end
  end
end