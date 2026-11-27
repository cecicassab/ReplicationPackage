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
      {house, color, nationality, drink, hobby}
    end
    |> Enum.filter(&valid?/1)
    |> Enum.group_by(&elem(&1, 1), &elem(&1, 0))
    |> Map.values()
    |> Enum.map(&Enum.sort/1)
    |> Enum.reduce([], fn houses_for_color, acc ->
      acc ++ houses_for_color
    end)
    |> Enum.filter(&valid?/1)
    |> Enum.take(1)
    |> case do
      [] -> {:error, "No solution found"}
      [{_, _, _, drink, _}] -> {:ok, [{_, _, _, drink, _}]}
    end
  end

  defp valid?({house, color, nationality, drink, hobby}) do
    # House rules
    house in 1..5 and
      # Nationality rules
      (nationality == :englishman and color == :red) or
      (nationality == :spaniard and pet == :dog) or
      (nationality == :ukrainian and drink == :tea) or
      (nationality == :norwegian and house == 1)

  end
end