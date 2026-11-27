defmodule Transpose do
  @doc """
  Given an input text, output it transposed.

  Rows become columns and columns become rows. See https://en.wikipedia.org/wiki/Transpose.

  If the input has rows of different lengths, this is to be solved as follows:
    * Pad to the left with spaces.
    * Don't pad to the right.

  ## Examples

    iex> Transpose.transpose("ABC\\nDE")
    "AD\\nBE\\nC"

    iex> Transpose.transpose("AB\\nDEF")
    "AD\\nBE\\n F"
  """

  @spec transpose(String.t()) :: String.t()
  def transpose(input) do
    lines = String.split(input, "\n")
    max_len = Enum.max(Enum.map(lines, &String.length/1))

    Enum.zip_with(lines, fn line ->
      String.pad_leading(line, max_len)
    end)
    |> Enum.transpose()
    |> Enum.map(&Enum.join/1)
    |> Enum.join("\n")
  end
end