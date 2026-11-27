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
          green == ivory + 1,
          englishman <- houses,
          spaniard <- houses -- [englishman],
          ukrainian <- houses -- [englishman, spaniard],
          norwegian <- houses -- [englishman, spaniard, ukrainian],
          norwegian == first,
          abs(norwegian - blue) == 1,
          painter <- houses -- [englishman, spaniard, ukrainian, norwegian],
          painter == yellow,
          drinks_water <- houses -- [englishman, spaniard, ukrainian, norwegian, painter],
          drinks_milk <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water],
          drinks_milk == third,
          owns_dog <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk],
          owns_dog == spaniard,
          drinks_coffee <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog],
          drinks_coffee == green,
          drinks_tea <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee],
          drinks_tea == ukrainian,
          owns_snails <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea],
          owns_fox <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails],
          abs(owns_fox - painter) == 1,
          owns_horse <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox],
          abs(owns_horse - painter) == 1,
          plays_football <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox, owns_horse],
          drinks_orange_juice <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox, owns_horse, plays_football],
          drinks_orange_juice == plays_football,
          plays_chess <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox, owns_horse, plays_football, drinks_orange_juice],
          japanese <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox, owns_horse, plays_football, drinks_orange_juice, plays_chess],
          japanese == plays_chess,
          owns_zebra <- houses -- [englishman, spaniard, ukrainian, norwegian, painter, drinks_water, drinks_milk, owns_dog, drinks_coffee, drinks_tea, owns_snails, owns_fox, owns_horse, plays_football, drinks_orange_juice, plays_chess, japanese],
          abs(owns_zebra - painter) == 1 or abs(owns_zebra - painter) == 2,
          abs(owns_fox - owns_snails) == 1,
          into: [],
          do: %{
            drinks_water: Enum.find_value(houses, fn h -> h == drinks_water end),
            owns_zebra: Enum.find_value(houses, fn h -> h == owns_zebra end)
          }

    Enum.find_value(solutions, fn solution ->
      case solution do
        %{drinks_water: water_house, owns_zebra: zebra_house} ->
          %{
            drinks_water: Enum.find([englishman: :englishman, spaniard: :spaniard, ukrainian: :ukrainian, norwegian: :norwegian, painter: :painter], fn {house, _} -> house == water_house end) |> elem(1),
            owns_zebra: Enum.find([englishman: :englishman, spaniard: :spaniard, ukrainian: :ukrainian, norwegian: :norwegian, painter: :painter, owns_snails: :snails, owns_fox: :fox, owns_horse: :horse, plays_football: :football, drinks_orange_juice: :orange_juice, plays_chess: :chess, japanese: :japanese, owns_zebra: :zebra], fn {house, _} -> house == zebra_house end) |> elem(1)
          }
        _ -> nil
      end
    end)
  end
end