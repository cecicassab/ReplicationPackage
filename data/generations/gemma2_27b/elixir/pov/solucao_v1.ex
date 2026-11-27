defmodule Pov do
  @typedoc """
  A tree, which is made of a node with several branches
  """
  @type tree :: {any, [tree]}

  @doc """
  Reparent a tree on a selected node.
  """
  @spec from_pov(tree :: tree, node :: any) :: {:ok, tree} | {:error, atom}
  def from_pov(tree, node) do
    case find_node(tree, node) do
      {:ok, path} -> {:ok, reparent(tree, path)}
      :error -> {:error, :not_found}
    end
  end

  defp find_node(tree, node) do
    case tree do
      {^node, _} -> {:ok, []}
      {_, children} ->
        Enum.find_value(children, fn child ->
          case find_node(child, node) do
            {:ok, path} -> {:ok, [tree | path]}
            :error -> :error
          end
        end)
    end
  end

  defp reparent(tree, path) do
    Enum.reduce(path, tree, fn {node, children}, acc ->
      {_, new_children} = acc
      {node, Enum.filter(new_children, &(&1 != acc))}
    end)
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case from_pov(tree, from) do
      {:ok, new_tree} ->
        case find_node(new_tree, to) do
          {:ok, path} -> {:ok, Enum.map(path, &elem(&1, 0))}
          :error -> {:error, :not_found}
        end
      {:error, _} -> {:error, :not_found}
    end
  end
end