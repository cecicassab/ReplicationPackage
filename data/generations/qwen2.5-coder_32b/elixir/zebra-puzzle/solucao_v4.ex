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
    houses = [1, 2, 3, 4, 5]
    colors = [:red, :green, :ivory, :yellow, :blue]
    nationalities = [:englishman, :spaniard, :ukrainian, :norwegian, :japanese]
    pets = [:dog, :snails, :fox, :horse, :zebra]
    drinks = [:coffee, :tea, :milk, :orange_juice, :water]
    hobbies = [:dancing, :painter, :reading, :football, :chess]

    for color <- perm(colors),
        nationality <- perm(nationalities),
        pet <- perm(pets),
        drink <- perm(drinks),
        hobby <- perm(hobbies),
        color === :red and nationality === :englishman and
        color === :green and drink === :coffee and
        nationality === :spaniard and pet === :dog and
        nationality === :ukrainian and drink === :tea and
        Enum.find_index(color, &(&1 === :green)) === Enum.find_index(color, &(&1 === :ivory)) + 1 and
        nationality === :norwegian and Enum.find_index(house, &(&1 === 1)) === Enum.find_index(nationality, &(&1 === :norwegian)) and
        Enum.find_index(hobby, &(&1 === :reading)) in [Enum.find_index(pet, &(&1 === :fox)) - 1, Enum.find_index(pet, &(&1 === :fox)) + 1] and
        hobby === :painter and Enum.find_index(hobby, &(&1 === :painter)) in [Enum.find_index(pet, &(&1 === :horse)) - 1, Enum.find_index(pet, &(&1 === :horse)) + 1] and
        hobby === :football and drink === :orange_juice and
        nationality === :japanese and hobby === :chess and
        Enum.find_index(nationality, &(&1 === :norwegian)) in [Enum.find_index(color, &(&1 === :blue)) - 1, Enum.find_index(color, &(&1 === :blue)) + 1] and
        Enum.find_index(drink, &(&1 === :milk)) === Enum.find_index(house, &(&1 === 3)) do
      %{
        drinks_water: Enum.at(nationality, Enum.find_index(drink, &(&1 === :water))),
        owns_zebra: Enum.at(nationality, Enum.find_index(pet, &(&1 === :zebra)))
      }
    end
    |> hd
  end

  defp perm(list), do: perm(list, [])

  defp perm([], acc), do: [acc]
  defp perm(list, acc) do
    for x <- list, y <- perm(list -- [x], [x | acc]), do: y
  end
end