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
          [red, green, ivory, yellow, blue] == Enum.sort([red, green, ivory, yellow, blue]),
          englishman <- houses,
          spaniard <- houses -- [englishman],
          ukrainian <- houses -- [englishman, spaniard],
          norwegian <- houses -- [englishman, spaniard, ukrainian],
          japanese <- houses -- [englishman, spaniard, ukrainian, norwegian],
          [englishman, spaniard, ukrainian, norwegian, japanese] == Enum.sort([englishman, spaniard, ukrainian, norwegian, japanese]),
          dog <- houses,
          snails <- houses -- [dog],
          fox <- houses -- [dog, snails],
          horse <- houses -- [dog, snails, fox],
          zebra <- houses -- [dog, snails, fox, horse],
          [dog, snails, fox, horse, zebra] == Enum.sort([dog, snails, fox, horse, zebra]),
          coffee <- houses,
          tea <- houses -- [coffee],
          milk <- houses -- [coffee, tea],
          orange_juice <- houses -- [coffee, tea, milk],
          water <- houses -- [coffee, tea, milk, orange_juice],
          [coffee, tea, milk, orange_juice, water] == Enum.sort([coffee, tea, milk, orange_juice, water]),
          dancing <- houses,
          reading <- houses -- [dancing],
          playing_football <- houses -- [dancing, reading],
          playing_chess <- houses -- [dancing, reading, playing_football],
          [dancing, reading, playing_football, playing_chess] == Enum.sort([dancing, reading, playing_football, playing_chess]),
          true <- green == ivory + 1,
          true <- norwegian == first,
          true <- abs(norwegian - blue) == 1,
          true <- abs(spaniard - fox) == 1,
          true <- abs(painter - horse) == 1,
          true <- painter == yellow,
          true <- milk == third,
          true <- playing_football == orange_juice,
          true <- playing_chess == japanese,
          into: [],
          do: %{
            drinks_water: Enum.find_value([englishman, spaniard, ukrainian, norwegian, japanese], fn person ->
              if person == water, do: person
            end),
            owns_zebra: Enum.find_value([englishman, spaniard, ukrainian, norwegian, japanese], fn person ->
              if person == zebra, do: person
            end)
          }

    Enum.find(solutions, fn solution -> solution[:drinks_water] != nil and solution[:owns_zebra] != nil end)
  end
end