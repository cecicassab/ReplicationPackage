defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    lines = for [a, b] <- Enum.chunk_every(strings, 2, 1, :discard) do
      "For want of a #{a} the #{b} was lost."
    end

    final_line = "And all for the want of a #{List.first(strings)}."
    Enum.join(lines ++ [final_line], "\n")
  end
end