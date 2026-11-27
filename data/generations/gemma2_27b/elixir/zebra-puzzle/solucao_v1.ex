defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    {:ok, solution} = solve_puzzle()
    Enum.find(solution, fn {_, _, _, drink, _} -> drink == :water end) |> elem(0)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    {:ok, solution} = solve_puzzle()
    Enum.find(solution, fn {_, pet, _, _, _} -> pet == :zebra end) |> elem(0)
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
      {house, color, nationality, drink, hobby}
    end
    |> Enum.filter(&valid?/1)
    |> Enum.group_by(&elem(&1, 0), &tl/1)
    |> Enum.map(fn {house, possibilities} ->
      {house, Enum.filter(possibilities, &valid_combination?/1)}
    end)
    |> Enum.reduce(%{}, fn {house, possibilities}, acc ->
      Map.put(acc, house, possibilities)
    end)
    |> Map.values()
    |> Enum.reduce([], fn possibilities, acc ->
      acc ++ possibilities
    end)
  end

  defp valid?({house, color, nationality, drink, hobby}) do
    case house do
      1 -> nationality == :norwegian
      3 -> drink == :milk
      _ -> true
    end and
    case color do
      :green -> house == 2
      :ivory -> house == 1
      _ -> true
    end and
    case nationality do
      :englishman -> color == :red
      :spaniard -> pet == :dog
      :ukrainian -> drink == :tea
      :japanese -> hobby == :chess
      _ -> true
    end and
    case pet do
      :snail -> hobby == :dancing
      :dog -> nationality == :spaniard
      :fox -> Enum.member?(Enum.to_list(1..5), house - 1)
      :horse -> Enum.member?(Enum.to_list(1..5), house + 1)
      _ -> true
    end and
    case drink do
      :orange_juice -> hobby == :football
      _ -> true
    end and
    case hobby do
      :reading -> Enum.member?(Enum.to_list(1..5), house - 1)
      _ -> true
    end
  end

  defp valid_combination?([_, _, _, _, _] = combination) do
    Enum.all?(combination, fn {_, _, _, drink, _} -> drink != :water end)
  end
end