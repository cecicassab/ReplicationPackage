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
    c = Integer.floor(ceil(sqrt(len)))
    r = Integer.floor(len / c)
    r = if len % c == 0, do: r, else: r + 1

    encoded = for i <- 0..(c-1) do
      for j <- 0..(r-1) do
        idx = i + j * c
        if idx < len, do: String.at(str, idx), else: " "
      end
      |> Enum.join("")
    end
    |> Enum.join(" ")
  end
end