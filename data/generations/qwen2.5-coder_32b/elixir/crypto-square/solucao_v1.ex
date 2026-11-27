defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    normalized = str
                 |> String.downcase()
                 |> String.replace(~r/[^a-z0-9]/, "")

    length = String.length(normalized)
    c = :math.sqrt(length)
        |> :math.ceil()
        |> round()

    rows = normalized
           |> String.graphemes()
           |> Enum.chunk_every(c, c, :pad)

    encoded = for col <- 0..(c-1) do
      for row <- rows, do: Enum.at(row, col, " ")
    end
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")

    encoded
  end
end