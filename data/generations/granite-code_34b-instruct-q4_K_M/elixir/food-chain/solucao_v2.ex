defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    Enum.map(start..stop, &verse/1)
    |> Enum.join("\n")
  end

  defp verse(1), do: """
  I know an old lady who swallowed a fly.
  I don't know why she swallowed the fly. Perhaps she'll die.
  """

  defp verse(n) when n > 1 do
    """
    I know an old lady who swallowed a #{animal(n)}.
    #{song(n - 1)}
    """
  end

  defp song(1), do: "She swallowed the fly. I don't know why she swallowed the fly. Perhaps she'll die."
  defp song(n) when n > 1, do: "She swallowed the #{animal(n - 1)} to catch the #{animal(n)}. #{song(n - 1)}"

  defp animal(1), do: "fly"
  defp animal(2), do: "spider"
  defp animal(3), do: "bird"
  defp animal(4), do: "cat"
  defp animal(5), do: "dog"
  defp animal(6), do: "goat"
  defp animal(7), do: "cow"
  defp animal(8), do: "horse"
end