defmodule ZebraPuzzle do
  @doc """
  Determine who drinks the water
  """
  @spec drinks_water() :: atom
  def drinks_water() do
    solve_puzzle() |> Enum.find_value(fn {person, "water"} -> person end)
  end

  @doc """
  Determine who owns the zebra
  """
  @spec owns_zebra() :: atom
  def owns_zebra() do
    solve_puzzle() |> Enum.find_value(fn {person, "zebra"} -> person end)
  end

  defp solve_puzzle() do
    houses = 1..5

    Enum.reduce_while(all_permutations(houses), {:error, []}, fn
      (perm, {:error, _}) ->
        if valid_solution?(perm) do
          {:halt, {:ok, perm}}
        else
          {:cont, {:error, []}}
        end
    end)
    |> case do
      {:ok, perm} -> Enum.zip(perm, [:red, :green, :ivory, :yellow, :blue])
      _ -> []
    end
    |> Enum.map(&elem(&1, 1))
    |> Enum.zip([:englishman, :spaniard, :ukrainian, :norwegian, :japanese])
    |> Enum.map(&elem(&1, 1))
    |> Enum.zip([:dog, :snail, :fox, :horse, :zebra])
    |> Enum.map(&elem(&1, 1))
    |> Enum.zip([:coffee, :tea, :milk, :orange_juice, :water])
    |> Enum.map(&elem(&1, 1))
    |> Enum.zip([:dancing, :painter, :reading, :football, :chess])
    |> Enum.map(&elem(&1, 1))
  end

  defp all_permutations(list) do
    Stream.unfold(list, fn
      [] -> nil
      list -> {Enum.sort(list), Enum.sort(list, :desc)}
    end)
    |> Stream.flat_map(&permutations/1)
  end

  defp permutations([]), do: [[]]
  defp permutations(list), do: for(x <- list, rest <- permutations(list -- [x]), do: [x | rest])

  defp valid_solution?(perm) do
    Enum.all?([
      Enum.at(perm, 0) == :norwegian,
      Enum.at(perm, 2) == :green,
      Enum.at(perm, 3) == :ivory,
      Enum.at(perm, 0) + 1 == Enum.find_index(perm, &(&1 == :blue)),
      Enum.at(perm, 1) == :englishman,
      Enum.at(perm, 2) == :green,
      Enum.at(perm, 2) == :coffee,
      Enum.at(perm, 3) == :ukrainian,
      Enum.at(perm, 3) == :tea,
      Enum.at(perm, 4) == :spaniard,
      Enum.at(perm, 4) == :dog,
      Enum.at(perm, 1) + 1 == Enum.find_index(perm, &(&1 == :fox)),
      Enum.at(perm, 2) + 1 == Enum.find_index(perm, &(&1 == :horse)),
      Enum.at(perm, 3) == :football,
      Enum.at(perm, 4) == :japanese,
      Enum.at(perm, 4) == :chess
    ])
  end
end