defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    {:ok, solution} = solve()
    Enum.find(solution, fn {_, _, _, drink, _} -> drink == :water end) |> elem(0)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    {:ok, solution} = solve()
    Enum.find(solution, fn {_, pet, _, _, _} -> pet == :zebra end) |> elem(0)
  end

  defp solve() do
    houses = 1..5 |> Enum.to_list()
    colors = [:red, :green, :ivory, :yellow, :blue]
    nationalities = [:englishman, :spaniard, :ukrainian, :japanese, :norwegian]
    pets = [:dog, :snail, :fox, :horse, :zebra]
    drinks = [:coffee, :tea, :milk, :orange_juice, :water]
    hobbies = [:dancing, :painting, :reading, :football, :chess]

    for house <- houses,
        color <- colors,
        nationality <- nationalities,
        pet <- pets,
        drink <- drinks,
        hobby <- hobbies do
      {house, color, nationality, drink, hobby}
    end
    |> Enum.filter(&valid?/1)
    |> Enum.group_by(&elem(&1, 1), &elem(&1, 0))
    |> Enum.map(fn {color, houses} ->
      {color, houses}
    end)
    |> Enum.reduce([], fn {color, houses}, acc ->
      acc ++ houses
    end)
    |> Enum.uniq()
    |> case do
      [] -> {:error, "No solution found"}
      solution -> {:ok, solution}
    end
  end

  defp valid?({house, color, nationality, drink, hobby}) do
    # Rule 1: There are five houses.
    house in 1..5

    # Rule 2: The Englishman lives in the red house.
    and (nationality == :englishman and color == :red) or (nationality != :englishman and color != :red)

    # Rule 3: The Spaniard owns the dog.
    and (nationality == :spaniard and pet == :dog) or (nationality != :spaniard and pet != :dog)

    # Rule 4: The person in the green house drinks coffee.
    and (color == :green and drink == :coffee) or (color != :green and drink != :coffee)

    # Rule 5: The Ukrainian drinks tea.
    and (nationality == :ukrainian and drink == :tea) or (nationality != :ukrainian and drink != :tea)

    # Rule 6: The green house is immediately to the right of the ivory house.
    and (color == :green and Enum.member?(houses, house - 1) and Enum.at(houses, house - 1) == :ivory) or (color != :green)

    # Rule 7: The snail owner likes to go dancing.
    and (pet == :snail and hobby == :dancing) or (pet != :snail and hobby != :dancing)

    # Rule 8: The person in the yellow house is a painter.
    and (color == :yellow and hobby == :painting) or (color != :yellow and hobby != :painting)

    # Rule 9: The person in the middle house drinks milk.
    and (house == 3 and drink == :milk) or (house != 3 and drink != :milk)

    # Rule 10: The Norwegian lives in the first house.
    and (nationality == :norwegian and house == 1) or (nationality != :norwegian and house != 1)

    # Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
    and (hobby == :reading and Enum.member?(houses, house - 1) and Enum.at(houses, house - 1) == :fox) or (hobby != :reading)

    # Rule 12: The painter's house is next to the house with the horse.
    and (hobby == :painting and Enum.member?(houses, house - 1) and Enum.at(houses, house - 1) == :horse) or (hobby != :painting)

    # Rule 13: The person who plays football drinks orange juice.
    and (hobby == :football and drink == :orange_juice) or (hobby != :football and drink != :orange_juice)

    # Rule 14: The Japanese person plays chess.
    and (nationality == :japanese and hobby == :chess) or (nationality != :japanese and hobby != :chess)

    # Rule 15: The Norwegian lives next to the blue house.
    and (nationality == :norwegian and Enum.member?(houses, house + 1) and Enum.at(houses, house + 1) == :blue) or (nationality != :norwegian)
  end
end