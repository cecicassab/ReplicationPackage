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
    |> String.downcase
    |> String.replace(~r/[^a-z]/, "")
    |> square_code
  end

  defp square_code(str) do
    str_len = String.length(str)
    row_count = :math.sqrt(str_len) |> round
    col_count = calculate_col_count(row_count, str_len)
    str
    |> String.graphemes
    |> Enum.chunk_every(col_count)
    |> Enum.map(&Enum.join(&1, ""))
    |> Enum.join(" ")
  end

  defp calculate_col_count(row_count, str_len) do
    if row_count * row_count == str_len do
      row_count
    else
      row_count + 1
    end
  end
end