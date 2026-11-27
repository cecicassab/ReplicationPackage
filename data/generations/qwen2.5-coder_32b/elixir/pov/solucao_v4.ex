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
      nil -> {:error, :node_not_found}
      path -> {:ok, reparent(tree, path)}
    end
  end

  defp find_node({root, branches}, target) do
    if root == target do
      [root]
    else
      branches
      |> Enum.map(&find_node(&1, target))
      |> Enum.find_value(nil, fn
        nil -> nil
        path -> [root | path]
      end)
    end
  end

  defp reparent({root, branches}, [root | rest]) do
    {root, reparent_children(branches, rest)}
  end

  defp reparent_children(branches, [new_root | rest]) do
    {new_root, new_branches} =
      Enum.find(branches, fn {node, _} -> node == new_root end)

    other_branches = Enum.reject(branches, fn {node, _} -> node == new_root end)

    new_branches = [{root, other_branches} | new_branches]

    reparent({new_root, new_branches}, rest)
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_node(tree, from) do
      nil -> {:error, :node_not_found}
      path_from_root ->
        case find_node(tree, to) do
          nil -> {:error, :node_not_found}
          path_to_root ->
            common_ancestor = Enum.find(path_from_root, fn node -> node in path_to_root end)
            path_from_common_ancestor_to_from = Enum.reverse(Enum.take_while(path_from_root, &(&1 != common_ancestor)))
            path_from_common_ancestor_to_to = Enum.drop_while(path_to_root, &(&1 != common_ancestor))
            {:ok, path_from_common_ancestor_to_from ++ path_from_common_ancestor_to_to}
        end
    end
  end
end