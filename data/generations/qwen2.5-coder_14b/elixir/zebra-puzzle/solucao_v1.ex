defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve_puzzle() |> Enum.find_value(fn {_, _, _, _, drink, _} -> if drink == :water, do: :norwegian end)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve_puzzle() |> Enum.find_value(fn {_, _, pet, _, _, _} -> if pet == :zebra, do: :norwegian end)
  end

  defp solve_puzzle() do
    colors = [:red, :green, :ivory, :yellow, :blue]
    nationalities = [:englishman, :spaniard, :ukrainian, :norwegian, :japanese]
    pets = [:dog, :snail, :fox, :horse, :zebra]
    drinks = [:coffee, :tea, :milk, :orange_juice, :water]
    hobbies = [:dancing, :painter, :reading, :football, :chess]

    Enum.permutations(colors)
    |> Enum.filter(&constraint_6/1)
    |> Enum.filter(&constraint_15/1)
    |> Enum.map(&zip/1)
    |> Enum.filter(&constraint_2/1)
    |> Enum.filter(&constraint_3/1)
    |> Enum.filter(&constraint_4/1)
    |> Enum.filter(&constraint_5/1)
    |> Enum.filter(&constraint_7/1)
    |> Enum.filter(&constraint_8/1)
    |> Enum.filter(&constraint_9/1)
    |> Enum.filter(&constraint_10/1)
    |> Enum.filter(&constraint_11/1)
    |> Enum.filter(&constraint_12/1)
    |> Enum.filter(&constraint_13/1)
    |> Enum.filter(&constraint_14/1)
    |> Enum.map(&unzip/1)
    |> Enum.find(&valid_solution?/1)
  end

  defp constraint_6(colors), do: Enum.find_index(colors, &(&1 == :green)) == Enum.find_index(colors, &(&1 == :ivory)) + 1

  defp constraint_15(colors), do: Enum.find_index(colors, &(&1 == :blue)) == Enum.find_index(colors, &(&1 == :norwegian)) + 1

  defp constraint_2({colors, nationalities, _, _, _, _}), do: Enum.find_index(colors, &(&1 == :red)) == Enum.find_index(nationalities, &(&1 == :englishman))

  defp constraint_3({_, nationalities, pets, _, _, _}), do: Enum.find_index(nationalities, &(&1 == :spaniard)) == Enum.find_index(pets, &(&1 == :dog))

  defp constraint_4({colors, _, _, drinks, _, _}), do: Enum.find_index(colors, &(&1 == :green)) == Enum.find_index(drinks, &(&1 == :coffee))

  defp constraint_5({_, nationalities, _, drinks, _, _}), do: Enum.find_index(nationalities, &(&1 == :ukrainian)) == Enum.find_index(drinks, &(&1 == :tea))

  defp constraint_7({_, _, hobbies, _, _, _}), do: Enum.find_index(hobbies, &(&1 == :dancing)) == Enum.find_index(hobbies, &(&1 == :painter)) + 1

  defp constraint_8({colors, nationalities, _, _, _, _}), do: Enum.find_index(colors, &(&1 == :yellow)) == Enum.find_index(nationalities, &(&1 == :painter))

  defp constraint_9({colors, _, drinks, _, _, _}), do: Enum.find_index(colors, &(&1 == :middle)) == Enum.find_index(drinks, &(&1 == :milk))

  defp constraint_10({colors, nationalities, _, _, _, _}), do: Enum.find_index(colors, &(&1 == :first)) == Enum.find_index(nationalities, &(&1 == :norwegian))

  defp constraint_11({_, nationalities, pets, _, _, _}), do: Enum.abs(Enum.find_index(nationalities, &(&1 == :reading)) - Enum.find_index(pets, &(&1 == :fox))) == 1

  defp constraint_12({colors, nationalities, pets, _, _, _}), do: Enum.abs(Enum.find_index(nationalities, &(&1 == :painter)) - Enum.find_index(pets, &(&1 == :horse))) == 1

  defp constraint_13({_, _, _, drinks, _, _}), do: Enum.find_index(drinks, &(&1 == :orange_juice)) == Enum.find_index(hobbies, &(&1 == :football))

  defp constraint_14({_, nationalities, _, _, _, hobbies}), do: Enum.find_index(nationalities, &(&1 == :japanese)) == Enum.find_index(hobbies, &(&1 == :chess))

  defp zip(colors) do
    {colors, nationalities, pets, drinks, hobbies} = Enum.unzip(Enum.zip(colors, nationalities, pets, drinks, hobbies))
    {colors, nationalities, pets, drinks, hobbies}
  end

  defp unzip({colors, nationalities, pets, drinks, hobbies}) do
    Enum.zip(colors, nationalities, pets, drinks, hobbies)
  end

  defp valid_solution?({colors, nationalities, pets, drinks, hobbies}) do
    Enum.uniq(colors) == colors and
    Enum.uniq(nationalities) == nationalities and
    Enum.uniq(pets) == pets and
    Enum.uniq(drinks) == drinks and
    Enum.uniq(hobbies) == hobbies
  end
end