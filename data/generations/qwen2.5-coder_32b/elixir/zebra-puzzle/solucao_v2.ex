defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve()[:drinks_water]
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve()[:owns_zebra]
  end

  defp solve() do
    houses = [first, second, third, fourth, fifth] = [1, 2, 3, 4, 5]

    solutions =
      for red <- houses,
          green <- houses -- [red],
          ivory <- houses -- [red, green],
          yellow <- houses -- [red, green, ivory],
          blue <- houses -- [red, green, ivory, yellow],
          red == 1 or blue == 1 or abs(red - blue) == 1,
          green == ivory + 1,
          englishman <- houses,
          spaniard <- houses -- [englishman],
          ukrainian <- houses -- [englishman, spaniard],
          norwegian <- houses -- [englishman, spaniard, ukrainian],
          norwegian == 1 or abs(norwegian - blue) == 1,
          englishman == red,
          spaniard == :dog,
          green == :coffee,
          ukrainian == :tea,
          painter <- houses -- [englishman, spaniard, ukrainian, norwegian],
          painter == yellow,
          third == :milk,
          owner_of_snails <- houses -- [englishman, spaniard, ukrainian, norwegian, painter],
          owner_of_snails == :dancing,
          owner_of_football <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, owner_of_snails],
          owner_of_football == :orange_juice,
          owner_of_horse <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, owner_of_snails, owner_of_football],
          owner_of_fox <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, owner_of_snails, owner_of_football, owner_of_horse],
          owner_of_football == second or owner_of_football == fourth,
          abs(owner_of_fox - painter) == 1,
          abs(owner_of_horse - painter) == 1,
          japanese <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, owner_of_snails, owner_of_football, owner_of_horse, owner_of_fox],
          japanese == :chess,
          into: [],
          do: %{
            drinks_water: Enum.find_value(houses, fn house -> if house == third, do: house end),
            owns_zebra: Enum.find_value(houses, fn house -> if house == japanese, do: :zebra end)
          }

    Enum.find(solutions, fn solution -> solution[:drinks_water] != nil and solution[:owns_zebra] != nil end)
  end
end