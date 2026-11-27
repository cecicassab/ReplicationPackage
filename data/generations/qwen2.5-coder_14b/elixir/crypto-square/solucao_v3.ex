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
    |> normalize
    |> build_rectangle
    |> encode_columns
  end

  defp normalize(str) do
    str
    |> String.downcase()
    |> String.replace(~r/[^a-z0-9]/, "")
  end

  defp build_rectangle(normalized) do
    length = String.length(normalized)
    {rows, cols} = dimensions(length)

    normalized
    |> String.graphemes()
    |> Enum.chunk_every(cols)
    |> Enum.map(&String.pad_trailing(&1, cols))
  end

  defp dimensions(length) do
    c = :math.sqrt(length) |> Float.ceil() |> trunc()
    r = div(length + c - 1, c)
    {r, c}
  end

  defp encode_columns(rectangle) do
    {rows, cols} = {length(Enum.at(rectangle, 0)), length(rectangle)}

    0..(cols - 1)
    |> Enum.map(fn col ->
      rectangle
      |> Enum.map(&String.at(&1, col))
      |> Enum.join()
    end)
    |> Enum.join(" ")
  end
end