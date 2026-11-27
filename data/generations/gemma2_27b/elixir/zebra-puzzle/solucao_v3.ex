defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    {:ok, solution} = solve_puzzle()
    Enum.find(solution, fn {_, _, drink, _} -> drink == :water end) |> elem(0)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    {:ok, solution} = solve_puzzle()
    Enum.find(solution, fn {_, pet, _, _} -> pet == :zebra end) |> elem(0)
  end

  defp solve_puzzle() do
    houses = 1..5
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
    |> Enum.group_by(&elem(&1, 0), &tl/1)
    |> Enum.map(fn {house, solutions} ->
      Enum.reduce(solutions, %{}, fn {_, color, nationality, pet, drink, hobby}, acc ->
        Map.put(acc, house, {color, nationality, pet, drink, hobby})
      end)
    end)
    |> Enum.find(&(&1 |> Map.values() |> Enum.all?(&is_nil/1)))
    |> case do
      nil -> {:error, "No solution found"}
      solution -> {:ok, solution}
    end
  end

  defp valid?({house, color, nationality, pet, drink, hobby}) do
    # House constraints
    house in 1..5 and
    # Nationality constraints
    (nationality == :englishman and color == :red) or
    (nationality == :spaniard and pet == :dog) or
    (nationality == :ukrainian and drink == :tea) or
    (nationality == :norwegian and house == 1)

  end
end