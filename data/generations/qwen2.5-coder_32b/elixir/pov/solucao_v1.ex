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
      :error -> {:error, :node_not_found}
    end
  end

  defp find_node({root, children}, target, path \\ []) do
    if root == target do
      {:ok, Enum.reverse([{root, []} | path])}
    else
      case Enum.find_value(children, :error, &find_node(&1, target, [{root, children} | path])) do
        :error -> :error
        path -> {:ok, path}
      end
    end
  end

  defp reparent({root, _}, [{root, _} | _] = path) do
    Enum.reduce(path, {root, []}, fn {parent, siblings}, {new_root, new_children} ->
      {parent, Enum.map(siblings, fn {sib, subs} -> if sib == new_root, do: {sib, new_children}, else: {sib, subs} end)}
    end)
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
            common_ancestor = Enum.find(path_from, fn {node, _} -> Enum.any?(path_to, fn {n, _} -> n == node end) end)
            path_from_common = Enum.take_while(path_from, fn {node, _} -> node != elem(common_ancestor, 0) end)
            path_to_common = Enum.drop_while(path_to, fn {node, _} -> node != elem(common_ancestor, 0) end)
            path = Enum.map(path_from_common, fn {node, _} -> node end) ++ Enum.reverse(Enum.map(path_to_common, fn {node, _} -> node end))
            {:ok, path}
          :error -> {:error, :to_node_not_found}
        end
      :error -> {:error, :from_node_not_found}
    end
  end
end