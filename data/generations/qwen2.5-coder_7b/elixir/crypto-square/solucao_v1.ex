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
    |> String.replace(~r/[^\w]/, "")
    |> then(&normalize_text/1)
    |> then(&create_rectangle/1)
    |> then(&read_columns/1)
    |> then(&add_spaces/1)
  end

  defp normalize_text(text), do: text

  defp create_rectangle(text) do
    length = String.length(text)
    rows = :math.sqrt(length)
    rows = if rem(length, rows) == 0, do: rows, else: rows + 1
    rows = round(rows)
    columns = div(length, rows)
    columns = if rem(length, rows) != 0, do: columns + 1, else: columns
    String.graphemes(text) |> Enum.chunk_every(columns)
  end

  defp read_columns(rectangle), do: Enum.zip_with(rectangle, &List.to_string/1)

  defp add_spaces(columns) do
    columns
    |> Enum.map(&String.pad_trailing(&1, length(columns)))
    |> Enum.join(" ")
  end
end