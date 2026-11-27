defmodule StringSeries do
  @doc """
  Given a string `s` and a positive integer `size`, return all substrings
  of that size. If `size` is greater than the length of `s`, or less than 1,
  return an empty list.
  """
  @spec slices(s :: String.t(), size :: integer) :: list(String.t())
  def slices(s, size) when size > String.length(s) or size < 1, do: []
  def slices(s, size), do: slices(s, size, 0)

  defp slices(_, size, stop) when stop + size > String.length(s), do: []
  defp slices(s, size, stop) do
    [String.slice(s, stop, size)] ++ slices(s, size, stop + 1)
  end
end