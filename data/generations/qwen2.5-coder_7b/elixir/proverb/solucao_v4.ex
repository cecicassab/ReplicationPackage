defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    strings
    |> Enum.map_join("\n", fn word ->
      "For want of a #{word} the #{Enum.at(strings, Enum.find_index(strings, &(&1 == word)) + 1)} was lost."
    end)
    |> Kernel.<>("\nAnd all for the want of a #{List.first(strings)}.")
  end
end