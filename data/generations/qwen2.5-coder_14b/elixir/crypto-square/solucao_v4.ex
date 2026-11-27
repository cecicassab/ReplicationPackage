defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    normalized = String.downcase(str) |> String.replace(~r/\W/, "")
    len = String.length(normalized)
    {rows, cols} = determine_dimensions(len)

    grid = build_grid(normalized, rows, cols)
    encoded = encode_columns(grid, cols)

    encoded
    |> Enum.map(&String.trim_trailing/1)
    |> Enum.join(" ")
  end

  defp determine_dimensions(len) do
    c = :math.sqrt(len) |> Float.ceil() |> trunc()
    r = div(len + c - 1, c)
    {r, c}
  end

  defp build_grid(normalized, rows, cols) do
    normalized
    |> String.graphemes()
    |> Enum.chunk_every(cols, cols, List.duplicate(" ", cols))
    |> Enum.take(rows)
  end

  defp encode_columns(grid, cols) do
    0..(cols - 1)
    |> Enum.map(fn col ->
      grid
      |> Enum.map(&Enum.at(&1, col))
      |> Enum.join()
    end)
  end
end