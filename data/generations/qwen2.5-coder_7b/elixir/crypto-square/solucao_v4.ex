defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    str
    |> String.downcase()
    |> String.replace(~r/[^a-z0-9]/i, "")
    |> then(&normalize_text/1)
    |> then(&encode_square/1)
  end

  defp normalize_text(text) do
    length = String.length(text)
    rows = :math.sqrt(length)
    {rows, cols} = if rem(rows, 1) == 0, do: {rows, rows}, else: {ceil(rows), floor(rows)}
    String.duplicate(text, rem(length, cols))
    |> String.slice(0, rows * cols)
    |> String.graphemes()
  end

  defp encode_square(text) do
    rows = :math.sqrt(String.length(text))
    rows = if rem(rows, 1) == 0, do: rows, else: ceil(rows)
    cols = div(String.length(text), rows)
    text
    |> Enum.chunk_every(cols)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end
end