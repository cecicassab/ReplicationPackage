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
      strings = strings |> Enum.take(length(strings) - 1) |> Enum.reverse()
      Enum.reduce(strings, "", fn x, acc ->
        acc <> "For want of a " <> x <> " the " <> last <> " was lost.\n"
      end) <> "And all for the want of a " <> last <> "."
    end
  end
end