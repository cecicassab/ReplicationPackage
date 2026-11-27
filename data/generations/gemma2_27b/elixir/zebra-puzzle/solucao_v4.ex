defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    {:ok, solution} = solve_zebra_puzzle()
    Enum.find(solution, fn {_, _, drink, _} -> drink == :water end) |> elem(0)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    {:ok, solution} = solve_zebra_puzzle()
    Enum.find(solution, fn {_, pet, _, _} -> pet == :zebra end) |> elem(0)
  end

  defp solve_zebra_puzzle() do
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
      {house, color, nationality, pet, drink, hobby}
    end
    |> Enum.filter(&valid?/1)
    |> Enum.group_by(&elem(&1, 2), &elem(&1, 0..5))
    |> Enum.map(fn {nationality, solutions} ->
      {nationality, Enum.min_by(solutions, fn {_, _, _, _, _, _} -> elem(solutions, 0) end)}
    end)
    |> Enum.reduce(%{}, fn {nationality, solution}, acc ->
      Map.put(acc, nationality, solution)
    end)
  end

  defp valid?({house, color, nationality, pet, drink, hobby}) do
    # House constraints
    house in 1..5 and
    # Nationality constraints
    (nationality == :englishman and color == :red) or
    (nationality == :spaniard and pet == :dog) or
    (nationality == :ukrainian and drink == :tea) or
    (nationality == :norwegian and house == 1) or
    (nationality == :japanese and hobby == :chess) and
    # Pet constraints
    (pet == :snail and hobby == :dancing) or
    (pet == :fox and hobby == :reading) or
    (pet == :horse and hobby == :painting) and
    # Drink constraints
    (drink == :milk and house == 3) or
    (drink == :orange_juice and hobby == :football) and
    # Color constraints
    (color == :green and Enum.member?(houses, house - 1) and Enum.at(houses, house - 1) |> Enum.member?(color))
  end
end