defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    strings
    |> Enum.map_join("\n", fn string ->
      "For want of a #{string} the #{Enum.at(strings, Enum.find_index(strings, &(&1 == string)) + 1)} was lost."
    end)
    |> Kernel.<>("\nAnd all for the want of a #{List.first(strings)}.")
  end
end