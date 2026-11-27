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
      path -> {:ok, reorient_tree(path)}
    end
  end

  defp find_node({root, branches}, target) do
    if root == target do
      [{root, []}]
    else
      branches
      |> Enum.map(&find_node(&1, target))
      |> Enum.find_value(nil, fn
        nil -> nil
        path -> [{root, branches -- path} | path]
      end)
    end
  end

  defp reorient_tree([{root, []}]), do: {root, []}
  defp reorient_tree([{root, branches} | rest]) do
    {new_root, new_branches} = reorient_tree(rest)
    {new_root, [{root, branches} | new_branches]}
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_path(tree, from, to) do
      nil -> {:error, :path_not_found}
      path -> {:ok, path}
    end
  end

  defp find_path({root, branches}, from, to) do
    if root == from do
      find_path_to_target(branches, to, [from])
    else
      branches
      |> Enum.find_value(nil, fn branch -> find_path(branch, from, to) end)
    end
  end

  defp find_path_to_target(branches, target, path) do
    Enum.find_value(branches, nil, fn {root, sub_branches} ->
      if root == target do
        Enum.reverse([root | path])
      else
        find_path_to_target(sub_branches, target, [root | path])
      end
    end)
  end
end