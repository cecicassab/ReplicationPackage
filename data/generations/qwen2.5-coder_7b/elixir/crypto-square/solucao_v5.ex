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
    |> String.replace(~r/[\s.,!?]/, "")
    |> then(&normalize_text/1)
    |> then(&create_rectangle/1)
    |> then(&read_columns/1)
    |> then(&add_spaces/1)
  end

  defp normalize_text(text), do: text

  defp create_rectangle(text) do
    length = String.length(text)
    rows = :math.sqrt(length) |> ceil()
    cols = div(length, rows) |> max(rows)
    String.graphemes(text) |> Enum.chunk_every(cols)
  end

  defp read_columns(rectangle) do
    Enum.zip_with(rectangle, fn row -> Enum.at(row, 0) end)
    |> Enum.map(&List.to_string/1)
  end

  defp add_spaces(columns) do
    columns
    |> Enum.map(&(&1 <> String.duplicate(" ", 1)))
    |> Enum.join(" ")
  end
end