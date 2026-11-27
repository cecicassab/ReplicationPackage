defmodule CryptoSquare do
  @doc """
  Encode string square methods
  ## Examples

    iex> CryptoSquare.encode("abcd")
    "ac bd"
  """
  @spec encode(String.t()) :: String.t()
  def encode(str) do
    normalized = String.downcase(str) |> String.replace(~r/\W/, "")
    len = String.length(normalized)
    {r, c} = determine_rectangle_size(len)

    normalized
    |> String.graphemes()
    |> Enum.chunk_every(c)
    |> Enum.map(&Enum.join/1)
    |> Enum.zip()
    |> Enum.map(&Tuple.to_list/1)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end

  defp determine_rectangle_size(len) do
    c = :math.sqrt(len) |> Float.ceil() |> trunc()
    r = div(len + c - 1, c)
    {r, c}
  end
end