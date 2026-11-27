defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve_puzzle()
    |> Enum.find(&match?({_, _, _, _, :water, _}, &1))
    |> elem(0)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve_puzzle()
    |> Enum.find(&match?({_, _, :zebra, _, _, _}, &1))
    |> elem(0)
  end

  defp solve_puzzle() do
    houses = for n <- 1..5, do: n

    Enum.filter_permutation([:norwegian, :englishman, :spaniard, :ukrainian, :japanese], houses)
    |> Enum.filter(fn residents ->
      Enum.filter_permutation([:red, :green, :ivory, :yellow, :blue], houses)
      |> Enum.any?(fn colors ->
        Enum.filter_permutation([:dog, :snail, :fox, :horse, :zebra], houses)
        |> Enum.any?(fn pets ->
          Enum.filter_permutation([:coffee, :tea, :milk, :orange_juice, :water], houses)
          |> Enum.any?(fn drinks ->
            Enum.filter_permutation([:dancing, :painter, :reading, :football, :chess], houses)
            |> Enum.any?(fn hobbies ->
              constraints_met?(residents, colors, pets, drinks, hobbies)
            end)
          end)
        end)
      end)
    end)
    |> Enum.map(&List.zip/1)
  end

  defp constraints_met?(residents, colors, pets, drinks, hobbies) do
    [
      Enum.at(residents, 0) == :norwegian,
      Enum.at(residents, Enum.find_index(colors, &(&1 == :red))) == :englishman,
      Enum.at(pets, Enum.find_index(residents, &(&1 == :spaniard))) == :dog,
      Enum.at(drinks, Enum.find_index(colors, &(&1 == :green))) == :coffee,
      Enum.at(drinks, Enum.find_index(residents, &(&1 == :ukrainian))) == :tea,
      Enum.at(colors, Enum.find_index(colors, &(&1 == :green))) == Enum.at(colors, Enum.find_index(colors, &(&1 == :ivory))) + 1,
      Enum.at(hobbies, Enum.find_index(residents, &(&1 == :spaniard))) == :dancing,
      Enum.at(residents, Enum.find_index(colors, &(&1 == :yellow))) == :painter,
      Enum.at(drinks, 3) == :milk,
      Enum.at(residents, 0) == :norwegian,
      abs(Enum.find_index(pets, &(&1 == :fox)) - Enum.find_index(hobbies, &(&1 == :reading))) == 1,
      abs(Enum.find_index(residents, &(&1 == :painter)) - Enum.find_index(pets, &(&1 == :horse))) == 1,
      Enum.at(drinks, Enum.find_index(hobbies, &(&1 == :football))) == :orange_juice,
      Enum.at(residents, Enum.find_index(hobbies, &(&1 == :chess))) == :japanese,
      abs(Enum.find_index(residents, &(&1 == :norwegian)) - Enum.find_index(colors, &(&1 == :blue))) == 1
    ]
    |> Enum.all?()
  end
end