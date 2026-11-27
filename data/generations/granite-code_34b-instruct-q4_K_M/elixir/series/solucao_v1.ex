defmodule StringSeries do
  @doc """
  Given a string `s` and a positive integer `size`, return all substrings
  of that size. If `size` is greater than the length of `s`, or less than 1,
  return an empty list.
  """
  @spec slices(s :: String.t(), size :: integer) :: list(String.t())
  def slices(s, size) when size > String.length(s) or size < 1 do
    []
  end
  def slices(s, size) do
    Enum.chunk(String.graphemes(s), size, size, [])
    |> Enum.map(&Enum.join/1)
  end
end