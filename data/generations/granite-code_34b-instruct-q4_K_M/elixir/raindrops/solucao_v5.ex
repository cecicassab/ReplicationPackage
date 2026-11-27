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
    raindrops = ["Pling", "Plang", "Plong"]

    result =
      Enum.reduce(0..2, "", fn index, acc ->
        factor = Enum.at(factors, index)
        raindrop = Enum.at(raindrops, index)

        if rem(number, factor) == 0 do
          acc <> raindrop
        else
          acc
        end
      end)

    if result == "" do
      Integer.to_string(number)
    else
      result
    end
  end
end