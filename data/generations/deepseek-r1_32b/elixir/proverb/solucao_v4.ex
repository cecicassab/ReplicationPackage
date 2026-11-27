defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    if strings == [] do
      ""
    else
      lines = for i <- 0..(length(strings) - 2) do
        current = strings[i]
        next_item = strings[i + 1]
        "For want of a #{current} the #{next_item} was lost."
      end
      final_line = "And all for the want of a #{strings[0]}."
      Enum.join(lines ++ [final_line], "\n")
    end
  end
end