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
    {r, c} = find_dimensions(len)

    grid = 
      normalized
      |> String.graphemes()
      |> Enum.chunk_every(c, c, :discard)
      |> Enum.map(&Enum.join/1)

    0..(c-1)
    |> Enum.map(fn col -> Enum.map(grid, &String.at(&1, col)) end)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end

  defp find_dimensions(len) do
    r = :math.sqrt(len) |> Float.floor() |> trunc()
    c = :math.sqrt(len) |> Float.ceil() |> trunc()

    if r * c >= len and c >= r and c - r <= 1 do
      {r, c}
    else
      find_dimensions(len, r + 1)
    end
  end

  defp find_dimensions(len, r) do
    c = :math.ceil(len / r) |> trunc()
    if r * c >= len and c >= r and c - r <= 1 do
      {r, c}
    else
      find_dimensions(len, r + 1)
    end
  end
end