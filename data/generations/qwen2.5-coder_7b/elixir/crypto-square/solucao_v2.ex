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
    len = String.length(text)
    {rows, cols} = calculate_dimensions(len)
    {rows, cols}
  end

  defp calculate_dimensions(len) do
    {rows, cols} = Enum.reduce_while(1..len, {nil, nil}, fn n, {rows, cols} ->
      if rows == nil and rem(len, n) == 0 do
        {:halt, {n, div(len, n)}}
      else
        {:cont, {rows, cols}}
      end
    end)
    {rows, cols} = {rows || div(len, 2), cols || div(len, 2)}
    {rows, cols}
  end

  defp format_encoded_message({rows, cols, text}) do
    text
    |> String.graphemes()
    |> Enum.chunk_every(cols)
    |> Enum.map(&Enum.join/1)
    |> Enum.join(" ")
  end
end