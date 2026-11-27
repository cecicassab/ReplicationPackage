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
    str
    |> String.codepoints
    |> Enum.chunk_every(square_root(str))
    |> Enum.map(&Enum.join(&1, ""))
    |> Enum.join(" ")
  end

  defp square_root(str) do
    str
    |> String.length
    |> :math.sqrt
    |> Float.ceil
    |> round
  end
end