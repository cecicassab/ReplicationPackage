defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    if strings == [] do
      ""
    else
      lines = []
      for i <- 0..(length(strings) - 2) do
        current = Enum.at(strings, i)
        next_item = Enum.at(strings, i + 1)
        line = "For want of a #{current} the #{next_item} was lost."
        lines = lines ++ [line]
      end
      final_line = "And all for the want of a #{Enum.at(strings, 0)}."
      lines = lines ++ [final_line]
      String.join(lines, "\n")
    end
  end
end