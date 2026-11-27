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
      {:error, :not_found} -> {:error, :not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_node(tree, to) do
      {:ok, path} ->
        case Enum.find_index(path, &(&1 == from)) do
          idx -> {:ok, Enum.slice(path, 0..idx)}
          nil -> {:error, :not_found}
        end
      {:error, :not_found} -> {:error, :not_found}
    end
  end

  defp find_node(tree, node) do
    find_node(tree, node, [])
  end

  defp find_node({node, children}, node, path) do
    {:ok, path ++ [node]}
  end

  defp find_node({_, children}, node, path) do
    case Enum.find(children, fn {child, _} -> child == node end) do
      {child, _} -> find_node({child, []}, node, path ++ [child])
      nil -> {:error, :not_found}
    end
  end

  defp reparent(tree, path) do
    Enum.reduce(path, tree, fn node, {parent, children} ->
      {new_parent, new_children} =
        case Enum.find_index(children, fn {child, _} -> child == node end) do
          idx ->
            {Enum.at(children, idx), List.delete_at(children, idx)}
        end
      {node, [ {new_parent, new_children} | Enum.map(new_children, fn {child, subtree} -> {child, reparent(subtree, path)} end)]}
    end)
  end
end