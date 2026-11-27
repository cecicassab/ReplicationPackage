defmodule FoodChain do
  @doc """
  Generate consecutive verses of the song 'I Know an Old Lady Who Swallowed a Fly'.
  """
  @spec recite(start :: integer, stop :: integer) :: String.t()
  def recite(start, stop) do
    start..stop
    |> Enum.map(&verse/1)
    |> Enum.join("\n\n")
  end

  defp verse(1) do
    """
    I know an old lady who swallowed a fly.
    I don't know why she swallowed the fly. Perhaps she'll die.
    """
  end

  defp verse(2) do
    """
    I know an old lady who swallowed a spider.
    It wriggled and jiggled and tickled inside her.
    #{cumulative(1)}
    """
  end

  defp verse(3) do
    """
    I know an old lady who swallowed a bird.
    How absurd to swallow a bird!
    #{cumulative(2)}
    """
  end

  defp verse(4) do
    """
    I know an old lady who swallowed a cat.
    Imagine that, to swallow a cat!
    #{cumulative(3)}
    """
  end

  defp verse(5) do
    """
    I know an old lady who swallowed a dog.
    What a hog, to swallow a dog!
    #{cumulative(4)}
    """
  end

  defp verse(6) do
    """
    I know an old lady who swallowed a goat.
    Just opened her throat and swallowed a goat!
    #{cumulative(5)}
    """
  end

  defp verse(7) do
    """
    I know an old lady who swallowed a cow.
    I don't know how she swallowed a cow!
    #{cumulative(6)}
    """
  end

  defp verse(8) do
    """
    I know an old lady who swallowed a horse.
    She's dead, of course!
    """
  end

  defp cumulative(n) when n > 0 do
    cumulative(n - 1) <> verse(n)
  end

  defp cumulative(0) do
    ""
  end
end