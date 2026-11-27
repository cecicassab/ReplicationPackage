defmodule Proverb do
  @doc """
  Generate a proverb from a list of strings.
  """
  @spec recite(strings :: [String.t()]) :: String.t()
  def recite(strings) do
    strings
    |> Enum.chunk_every(2, 1, :discard)
    |> Enum.map(&format_line/1)
    |> Enum.join("\n")
    |> Kernel.<>("\nAnd all for the want of a #{List.first(strings)}.")
  end

  defp format_line([first, second]) do
    "For want of a #{first} the #{second} was lost."
  end
end