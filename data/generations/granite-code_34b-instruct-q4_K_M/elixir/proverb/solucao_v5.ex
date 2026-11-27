defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    if length(strings) == 0 do
      ""
    else
      last = List.last(strings)
      Enum.join(
        Enum.map(0..(length(strings) - 2), fn i ->
          "For want of a #{Enum.at(strings, i)} the #{Enum.at(strings, i + 1)} was lost."
        end),
        "\n"
      ) <> "\nAnd all for the want of a #{last}."
    end
  end
end