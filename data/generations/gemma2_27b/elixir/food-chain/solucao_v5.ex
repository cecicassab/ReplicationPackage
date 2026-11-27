defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    Enum.reduce(start..stop, "", fn verse_number, acc ->
      acc <> verse(verse_number)
    end)
  end

  defp verse(1) do
    """
    I know an old lady who swallowed a fly.
    I don't know why she swallowed the fly. Perhaps she'll die.
    """
  end

  defp verse(verse_number) do
    animal = Enum.at(["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"], verse_number - 1)
    previous_animal = Enum.at(["fly", "spider", "bird", "cat", "dog", "goat", "cow"], verse_number - 2)

    """
    I know an old lady who swallowed a #{animal}.
    #{if verse_number == 2 do
      "I don't know why she swallowed the #{animal}. Perhaps she'll die."
    else
      "She swallowed the #{animal} to catch the #{previous_animal}."
    end}
    #{if verse_number > 2 do
      verse(verse_number - 1)
    else
      ""
    end}
    """
  end
end