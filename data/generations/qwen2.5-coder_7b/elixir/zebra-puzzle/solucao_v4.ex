defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve_puzzle() |> Enum.find(&(&1.drink == :water)) |> Map.get(:name)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve_puzzle() |> Enum.find(&(&1.pet == :zebra)) |> Map.get(:name)
  end

  defp solve_puzzle() do
    houses = 1..5 |> Enum.map(&%{index: &1, color: nil, nationality: nil, drink: nil, pet: nil, hobby: nil})

    houses = assign_color(houses)
    houses = assign_nationality(houses)
    houses = assign_drink(houses)
    houses = assign_pet(houses)
    houses = assign_hobby(houses)

    houses
  end

  defp assign_color(houses) do
    houses
    |> Enum.with_index(1)
    |> Enum.map(fn {house, index} ->
      cond do
        index == 1 -> Map.put(house, :color, :red)
        index == 2 -> Map.put(house, :color, :green)
        index == 3 -> Map.put(house, :color, :ivory)
        index == 4 -> Map.put(house, :color, :yellow)
        index == 5 -> Map.put(house, :color, :blue)
      end
    end)
  end

  defp assign_nationality(houses) do
    houses
    |> Enum.with_index(1)
    |> Enum.map(fn {house, index} ->
      cond do
        index == 1 -> Map.put(house, :nationality, :norwegian)
        index == 2 -> Map.put(house, :nationality, :englishman)
        index == 3 -> Map.put(house, :nationality, :spaniard)
        index == 4 -> Map.put(house, :nationality, :ukrainian)
        index == 5 -> Map.put(house, :nationality, :japanese)
      end
    end)
  end

  defp assign_drink(houses) do
    houses
    |> Enum.with_index(1)
    |> Enum.map(fn {house, index} ->
      cond do
        index == 1 -> Map.put(house, :drink, :milk)
        index == 2 -> Map.put(house, :drink, :coffee)
        index == 3 -> Map.put(house, :drink, :tea)
        index == 4 -> Map.put(house, :drink, :orange_juice)
        index == 5 -> Map.put(house, :drink, :water)
      end
    end)
  end

  defp assign_pet(houses) do
    houses
    |> Enum.with_index(1)
    |> Enum.map(fn {house, index} ->
      cond do
        index == 1 -> Map.put(house, :pet, :fox)
        index == 2 -> Map.put(house, :pet, :dog)
        index == 3 -> Map.put(house, :pet, :snail)
        index == 4 -> Map.put(house, :pet, :horse)
        index == 5 -> Map.put(house, :pet, :zebra)
      end
    end)
  end

  defp assign_hobby(houses) do
    houses
    |> Enum.with_index(1)
    |> Enum.map(fn {house, index} ->
      cond do
        index == 1 -> Map.put(house, :hobby, :painter)
        index == 2 -> Map.put(house, :hobby, :dancer)
        index == 3 -> Map.put(house, :hobby, :reader)
        index == 4 -> Map.put(house, :hobby, :football_player)
        index == 5 -> Map.put(house, :hobby, :chess_player)
      end
    end)
  end
end