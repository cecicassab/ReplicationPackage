defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    lines = Enum.each_cons(strings, 2) do |a, b|
      "For want of a #{a} the #{b} was lost."
    end

    if !Enum.empty?(strings) do
      last_line = "And all for the want of a #{hd(strings)}."
      lines = lines ++ [last_line]
    end

    Enum.join(lines, "\n")
  end
end