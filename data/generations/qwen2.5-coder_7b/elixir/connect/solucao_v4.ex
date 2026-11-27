```elixir
defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    width = String.length(Enum.at(board, 0))
    height = length(board)
    graph = build_graph(board, width, height)
    {winner, _} = flood_fill(graph, width, height)
    winner
  end

  defp build_graph(board, width, height) do
    Enum.reduce(0..(height - 1), %{}, fn y, acc ->
      Enum.reduce(0..(width - 1), acc, fn x, acc ->
        neighbors = get_neighbors(x, y, width, height)
        Map.put(acc, {x, y}, {board |> Enum.at(y) |> String.at(x), neighbors})
      end)
    end)
  end

  defp get_neighbors(x, y, width, height) do
    [
      {x - 1, y - 1}, {x, y - 1}, {x + 1, y - 1},
      {x - 1, y}, {x + 1, y},
      {x - 1, y + 1}, {x, y + 1}, {x + 1, y + 1}
    ]
    |> Enum.filter(fn {nx, ny} -> nx >= 0 and nx < width and ny >= 0 and ny < height end)
  end

  defp flood_fill(graph, width, height) do
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, 0, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, 0, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, x, height - 1, :X, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {winner, %{}}, fn y, {winner, visited} ->
      if winner == :none do
        {new_winner, new_visited} = flood_fill_from(graph, width - 1, y, :O, visited, width, height)
        {new_winner, new_visited}
      else
        {winner, visited}
      end
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {winner, %{}}, fn x, {winner, visited} ->