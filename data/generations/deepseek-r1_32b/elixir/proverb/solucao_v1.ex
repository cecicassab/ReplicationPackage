defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    if strings == [] do
      ""
    else
      pairs = Enum.zip(strings, strings[1..-1])
      lines = Enum.map(pairs, fn {a, b} ->
        "For want of a #{a} the #{b} was lost."
      end)
      last_line = "And all for the want of a #{strings[0]}."
      all_lines = lines ++ [last_line]
      Enum.join(all_lines, "\n")
    end
  end
end