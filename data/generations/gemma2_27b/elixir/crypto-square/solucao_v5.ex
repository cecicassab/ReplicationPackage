defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    str = String.downcase(str) |> String.replace(~r/[^a-z]/, "")
    len = String.length(str)
    c = ceil(:math.sqrt(len))
    r = floor(len / c)
    r = if c * r < len, do: r + 1, else: r

    encoded =
      for i <- 0..(c - 1) do
        for j <- 0..(r - 1) do
          idx = i + j * c
          if idx < len, do: String.at(str, idx), else: " "
        end
        |> Enum.join("")
      end
      |> Enum.join(" ")

    encoded
  end
end