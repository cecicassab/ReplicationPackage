defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    lines = Enum.map(0..(length(strings) - 2), fn i ->
      "For want of a #{Enum.at(strings, i)} the #{Enum.at(strings, i + 1)} was lost."
    end)
    final_line = "And all for the want of a #{List.first(strings)}."
    Enum.join(lines ++ [final_line], "\n")
  end
end