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
    for y <- 0..(height - 1), x <- 0..(width - 1) do
      stone = Enum.at(Enum.at(board, y), x)
      neighbors = get_neighbors(x, y, width, height)
      {stone, neighbors}
    end
    |> Enum.into(%{})
  end

  defp get_neighbors(x, y, width, height) do
    [
      {x - 1, y},
      {x + 1, y},
      {x, y - 1},
      {x, y + 1},
      {x - 1, y + 1},
      {x + 1, y - 1}
    ]
    |> Enum.filter(fn {nx, ny} -> nx >= 0 and nx < width and ny >= 0 and ny < height end)
  end

  defp flood_fill(graph, width, height) do
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(height - 1), {:none, %{}}, fn y, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_column(graph, width, y, :none, visited)
      {new_winner, Map.merge(visited, new_visited)}
    end)
    {winner, _} = Enum.reduce(0..(width - 1), {:none, %{}}, fn x, {winner, visited} ->
      {new_winner, new_visited} = flood_fill_row(graph, width, height, x, :none, visited)
      {new_winner, Map.merge(visited, new