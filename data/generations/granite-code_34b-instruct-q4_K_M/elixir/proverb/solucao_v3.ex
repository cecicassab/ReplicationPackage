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
      first = List.delete_at(strings, -1)
      first = Enum.map(first, &"For want of a #{&1} the #{last} was lost")
      first = Enum.join(first, "\n")
      "#{first}\nAnd all for the want of a #{last}."
    end
  end
end