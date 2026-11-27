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
    previous_animal = animals[i - 2]
    "I know an old lady who swallowed a #{animals[i - 1]}.\n" <>
      case i do
        2 -> "I don't know why she swallowed the #{animals[i - 1]}. Perhaps she'll die."
        _ -> "It #{action(i)} and #{action(i)} inside her.\n" <>
            "She swallowed the #{animals[i - 1]} to catch the #{previous_animal}.\n" <>
            verse(i - 1)
      end
  end

  defp action(i) do
    case i do
      2 -> "wriggled and jiggled and tickled"
      3 -> "flew around and around"
      4 -> "meowed and purred"
      5 -> "barked and wagged its tail"
      6 -> "bleated and butted"
      7 -> "mooed and chewed"
      8 -> "neighs and stomped"
    end
  end
end