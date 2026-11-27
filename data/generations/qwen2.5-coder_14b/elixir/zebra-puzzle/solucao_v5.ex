defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve_puzzle() |> Enum.find_value(fn {_, _, _, _, drink, _} -> if drink == :water, do: :norwegian end)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve_puzzle() |> Enum.find_value(fn {_, _, _, pet, _, _} -> if pet == :zebra, do: :norwegian end)
  end

  defp solve_puzzle() do
    houses = for i <- 1..5, do: i

    Enum.filter(permutations(houses), fn [englishman, spaniard, ukrainian, norwegian, japanese] ->
      Enum.filter(permutations(houses), fn [red, green, ivory, yellow, blue] ->
        Enum.filter(permutations(houses), fn [coffee, tea, milk, orange_juice, water] ->
          Enum.filter(permutations(houses), fn [dog, snail, fox, horse, zebra] ->
            Enum.filter(permutations(houses), fn [painter, dancer, reader, footballer, chess_player] ->
              englishman == red and
              spaniard == dog and
              green == coffee and
              ukrainian == tea and
              green == ivory + 1 and
              snail == dancer and
              yellow == painter and
              middle_house(milk) == 3 and
              norwegian == 1 and
              abs(reader - fox) == 1 and
              abs(painter - horse) == 1 and
              footballer == orange_juice and
              japanese == chess_player and
              abs(norwegian - blue) == 1
            end)
          end)
        end)
      end)
    end)
    |> List.first()
  end

  defp permutations(list), do: Enum.permutations(list)

  defp middle_house(middle), do: middle
end