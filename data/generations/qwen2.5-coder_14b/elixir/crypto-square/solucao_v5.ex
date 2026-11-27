defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    normalized = String.downcase(str) |> String.replace(~r/[^a-z0-9]/, "")
    len = String.length(normalized)
    {r, c} = find_dimensions(len)
    grid = build_grid(normalized, r, c)
    encode_grid(grid, c)
  end

  defp find_dimensions(len) do
    c = :math.sqrt(len) |> Float.ceil() |> trunc()
    r = div(len + c - 1, c)
    {r, c}
  end

  defp build_grid(normalized, r, c) do
    normalized
    |> String.graphemes()
    |> Enum.chunk_every(c, c, :discard)
    |> Enum.map(&String.pad_trailing(&1, c, " "))
  end

  defp encode_grid(grid, c) do
    0..(c-1)
    |> Enum.map(fn col -> Enum.map(grid, &String.at(&1, col)) end)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end
end