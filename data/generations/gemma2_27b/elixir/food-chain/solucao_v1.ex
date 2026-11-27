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
    "I know an old lady who swallowed a #{current_animal}.\n" <>
    case i do
      2 -> "I don't know why she swallowed the #{current_animal}. Perhaps she'll die."
      _ -> "How absurd to swallow a #{current_animal}!\nShe swallowed the #{current_animal} to catch the #{previous_animal} that #{action(previous_animal)}.\n#{verse(i-1)}"
    end
  end

  defp action(animal) do
    case animal do
      "fly" -> "flew"
      "spider" -> "wriggled and jiggled and tickled inside her"
      _ -> "ate"
    end
  end
end