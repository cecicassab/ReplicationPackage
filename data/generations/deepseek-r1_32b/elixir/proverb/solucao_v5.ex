defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    if strings == [] do
      ""
    else
      lines = Enum.map(Enum.each_cons(strings, 2), fn [x, y] -> "For want of a #{x} the #{y} was lost." end)
      last_line = "And all for the want of a #{hd(strings)}."
      all_lines = lines ++ [last_line]
      Enum.join(all_lines, "\n")
    end
  end
end