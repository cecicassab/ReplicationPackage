defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    str = String.downcase(str)
    str = String.replace(str, " ", "")
    str = String.replace(str, ".", "")
    str = String.replace(str, ",", "")
    len = String.length(str)
    c = ceil(:math.sqrt(len))
    r = floor(len / c)
    r = if r * c < len, do: r + 1, else: r
    matrix = String.codepoints(str) |> Enum.chunk_every(r)
    Enum.reduce(matrix, "", fn row, acc ->
      acc <> Enum.map(row, &Enum.at(&1, 0))
    end)
    |> String.trim()
  end
end