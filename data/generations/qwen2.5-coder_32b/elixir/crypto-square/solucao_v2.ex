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
    c = :math.ceil(:math.sqrt(length)) |> round()
    r = div(length + c - 1, c)

    encoded = for col <- 0..(c-1) do
      for row <- 0..(r-1) do
        String.at(normalized, row * c + col)
      end
      |> Enum.filter(& &1)
      |> Enum.join()
    end
    |> Enum.join(" ")

    encoded
  end
end