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
    |> calculate_dimensions()
    |> format_encoded_message()
  end

  defp calculate_dimensions(text) do
    length = String.length(text)
    {rows, cols} = calculate_dimensions(length)
    {rows, cols}
  end

  defp calculate_dimensions(length) do
    {rows, cols} = calculate_dimensions(length, 1, 1)
    {rows, cols}
  end

  defp calculate_dimensions(length, rows, cols) when rows * cols >= length and cols >= rows and cols - rows <= 1 do
    {rows, cols}
  end

  defp calculate_dimensions(length, rows, cols) do
    calculate_dimensions(length, rows + 1, cols)
  end

  defp format_encoded_message({rows, cols}, text) do
    text
    |> String.graphemes()
    |> Enum.chunk_every(rows)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end

  defp format_encoded_message({rows, cols}, text) do
    text
    |> String.graphemes()
    |> Enum.chunk_every(rows)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end
end