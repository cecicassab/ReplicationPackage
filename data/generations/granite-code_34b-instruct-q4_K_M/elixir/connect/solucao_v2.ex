defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> String.graphemes()
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp stone_at(x, y, stone, acc) do
    stone_at = {x, y}

    case acc do
      [{_, _, :X} | _] ->
        acc

      [{_, _, :O} | _] ->
        acc

      [{_, _, :empty} | _] ->
        [{stone_at, stone, :empty} | acc]

      _ ->
        [{stone_at, stone, :empty}]
    end
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone, x}, acc ->
        stone_at(x, y, stone, acc)
      end)
    end)
    |> winner()
  end

  defp winner(board) do
    board
    |> Enum.with_index()
    |> Enum.reduce([], fn {line, y}, acc ->
      line
      |> Enum.with_index()
      |> Enum.reduce(acc, fn {stone9,9,09,,9,,9,,1151,5,21,19,19,19,919,1,119,1811111159,19,13213111199,1,9,19,14,1111121811111,1112311151711,2111119,1619114911119,11111,11191181931191114,11711111111,1191,2111,1118131111111,1111,9119,,1,19,8,,119,,11,81,,1316719,9,116,1181191419,216176111111411,1118,123119,11191119,116119196111,13111113111111,181112211911111111111111119,9,11112119,1,121111111169116111111111111111111111211,11111118,1121711111181111111163,911111112111161111991111111101111,63,1118,111913,19,1311111111711111213111121111111,1111182118,12191111111