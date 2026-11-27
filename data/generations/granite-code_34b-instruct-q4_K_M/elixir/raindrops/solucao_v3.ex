defmodule Raindrops do
  @doc """
  Returns a string based on raindrop factors.

  - If the number contains 3 as a prime factor, output 'Pling'.
  - If the number contains 5 as a prime factor, output 'Plang'.
  - If the number contains 7 as a prime factor, output 'Plong'.
  - If the number does not contain 3, 5, or 7 as a prime factor,
    just pass the number's digits straight through.
  """
  @spec convert(pos_integer) :: String.t()
  def convert(number) do
    factors = [3, 5, 7]
    sounds = ["Pling", "Plang", "Plong"]
    convert_number(number, factors, sounds)
  end

  defp convert_number(number, [], _), do: number |> Integer.to_string()

  defp convert_number(number, [factor | factors], [sound | sounds]) do
    if rem(number, factor) == 0 do
      sound <> convert_number(number, factors, sounds)
    else
      convert_number(number, factors, sounds)
    end
  end
end