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
      {:ok, path} -> {:ok, reorient_tree(tree, path)}
      {:error, _} -> {:error, :node_not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_node(tree, from) do
      {:ok, path_from} ->
        case find_node(tree, to) do
          {:ok, path_to} ->
            common_ancestor = find_common_ancestor(path_from, path_to)
            {:ok, Enum.reverse(Enum.drop(path_from, Enum.count(path_from) - Enum.count(common_ancestor))) ++ Enum.drop(path_to, Enum.count(common_ancestor))}
          {:error, _} -> {:error, :to_node_not_found}
        end
      {:error, _} -> {:error, :from_node_not_found}
    end
  end

  defp find_node({node, children}, target) do
    if node == target do
      {:ok, [node]}
    else
      find_in_children(children, target, [node])
    end
  end

  defp find_in_children([], _target, _path), do: {:error, :not_found}

  defp find_in_children([child | rest], target, path) do
    case find_node(child, target) do
      {:ok, path_to_target} -> {:ok, Enum.reverse(path) ++ path_to_target}
      {:error, _} -> find_in_children(rest, target, path)
    end
  end

  defp reorient_tree(tree, path) do
    Enum.reduce(Enum.reverse(path), tree, fn node, acc ->
      {^node, children} = acc
      {node, Enum.filter(children, fn {child_node, _} -> child_node != hd(path) end) ++ [reorient_tree(acc, Enum.drop(path, 1))]}
    end)
  end

  defp find_common_ancestor(path1, path2) do
    Enum.zip(path1, path2)
    |> Enum.take_while(fn {a, b} -> a == b end)
    |> Enum.map(&elem(&1, 0))
  end
end