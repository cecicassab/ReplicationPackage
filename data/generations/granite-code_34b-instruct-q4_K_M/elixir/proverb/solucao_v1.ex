defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    count = length(strings)

    if count == 0 do
      ""
    else
      do_recite(strings, count)
    end
  end

  defp do_recite(strings, count) do
    last = List.last(strings)
    rest = List.delete_at(strings, count - 1)

    Enum.reduce(rest, "", fn x, acc ->
      acc <>
        "For want of a #{x} the #{last} was lost.\n"
    end) <> "And all for the want of a #{last}."
  end
end