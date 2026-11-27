defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    verses = [
      {"fly", "I don't know why she swallowed the fly. Perhaps she'll die.\n"},
      {"spider", "It wriggled and jiggled and tickled inside her.\n"},
      {"bird", "How absurd to swallow a bird!\n"},
      {"cat", "Imagine that, to swallow a cat!\n"},
      {"dog", "What a hog, to swallow a dog!\n"},
      {"goat", "Just opened her throat and swallowed a goat!\n"},
      {"cow", "I don't know how she swallowed a cow!\n"},
      {"horse", "She's dead, of course!\n"}
    ]

    Enum.map(start..stop, fn n ->
      animal = elem(Enum.at(verses, n - 1), 0)
      reason = elem(Enum.at(verses, n - 1), 1)

      verse =
        "I know an old lady who swallowed a #{animal}.\n" <>
        reason <>
        if n == 8 do
          ""
        else
          Enum.map((n - 1)..1, fn i ->
            prev_animal = elem(Enum.at(verses, i - 1), 0)
            prev_reason = elem(Enum.at(verses, i - 1), 1)

            if i == 2 do
              "She swallowed the spider to catch the fly.\n"
            else
              "She swallowed the #{animal} to catch the #{prev_animal}#{if i == 3, do: " that " <> prev_reason, else: ".\n"}
            end
          end) |> Enum.join("") <>
          "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        end

      verse
    end) |> Enum.join("\n")
  end
end