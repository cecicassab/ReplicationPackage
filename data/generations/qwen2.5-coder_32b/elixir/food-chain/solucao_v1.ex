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
    Enum.map(range, &verse/1)
  end

  defp verse(1), do: "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die."

  defp verse(2), do: "I know an old lady who swallowed a spider.\nIt wriggled and jiggled and tickled inside her.\n#{swallowed_to_catch(2)}"

  defp verse(3), do: "I know an old lady who swallowed a bird.\nHow absurd to swallow a bird!\n#{swallowed_to_catch(3)}"

  defp verse(4), do: "I know an old lady who swallowed a cat.\nImagine that, to swallow a cat!\n#{swallowed_to_catch(4)}"

  defp verse(5), do: "I know an old lady who swallowed a dog.\nWhat a hog, to swallow a dog!\n#{swallowed_to_catch(5)}"

  defp verse(6), do: "I know an old lady who swallowed a goat.\nJust opened her throat and swallowed a goat!\n#{swallowed_to_catch(6)}"

  defp verse(7), do: "I know an old lady who swallowed a cow.\nI don't know how she swallowed a cow!\n#{swallowed_to_catch(7)}"

  defp verse(8), do: "I know an old lady who swallowed a horse.\nShe's dead, of course!"

  defp swallowed_to_catch(2), do: "She swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."

  defp swallowed_to_catch(3), do: "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n#{swallowed_to_catch(2)}"

  defp swallowed_to_catch(4), do: "She swallowed the cat to catch the bird.\n#{swallowed_to_catch(3)}"

  defp swallowed_to_catch(5), do: "She swallowed the dog to catch the cat.\n#{swallowed_to_catch(4)}"

  defp swallowed_to_catch(6), do: "She swallowed the goat to catch the dog.\n#{swallowed_to_catch(5)}"

  defp swallowed_to_catch(7), do: "She swallowed the cow to catch the goat.\n#{swallowed_to_catch(6)}"
end