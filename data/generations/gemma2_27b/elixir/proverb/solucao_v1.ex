defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    Enum.zip(strings, Enum.drop(strings, 1))
    |> Enum.map(fn {a, b} -> "For want of a #{a} the #{b} was lost." end)
    |> Enum.join("\n")
    |> then(&(&1 <> "\nAnd all for the want of a #{Enum.at(strings, 0)}. "))
  end
end