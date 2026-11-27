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
    fly = Enum.at(@animals, n - 2)
    animal = Enum.at(@animals, n - 1)
    next_animal = Enum.at(@animals, n)
    """
    I know an old lady who swallowed a #{animal}.
    #{exception(animal, next_animal)}
    She swallowed the #{animal} to catch the #{fly}.
    #{conclusion(n)}
    """
  end

  defp exception("spider", "fly"), do: "It wriggled and jiggled and tickled inside her."
  defp exception("spider", next_animal), do: "She swallowed the spider to catch the #{next_animal} that wriggled and jiggled and tickled inside her."
  defp exception("bird", "spider"), do: "How absurd to swallow a bird!"
  defp exception("bird", next_animal), do: "She swallowed the bird to catch the #{next_animal}."
  defp exception("cat", "bird"), do: "Imagine that, to swallow a cat!"
  defp exception("cat", next_animal), do: "She swallowed the cat to catch the #{next_animal}."
  defp exception("dog", "cat"), do: "What a hog, to swallow a dog!"
  defp exception("dog", next_animal), do: "She swallowed the dog to catch the #{next_animal}."
  defp exception("goat", "dog"), do: "Just opened her throat and swallowed a goat!"
  defp exception("goat", next_animal), do: "She swallowed the goat to catch the #{next_animal}."
  defp exception("cow", "goat"), do: "I don't know how she swallowed a cow!"
  defp exception("cow", next_animal), do: "She swallowed the cow to catch the #{next_animal}."
  defp exception("horse", "cow"), do: "She's dead, of course!"
  defp exception("horse", next_animal), do: "She swallowed the horse to catch the #{next_animal}."

  defp conclusion(1), do: ""
  defp conclusion(n) when n == Enum.count(@animals), do: "I don't know why she swallowed the fly. Perhaps she'll die."
  defp conclusion(_), do: "She swallowed the #{Enum.at(@animals, n)} to catch the fly."

  @animals ~w(fly spider bird cat dog goat cow horse)
end