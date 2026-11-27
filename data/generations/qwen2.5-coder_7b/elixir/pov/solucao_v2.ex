defmodule Pov do
  @typedoc """
  A tree, which is made of a node with several branches
  """
  @type tree :: {any, [tree]}

  @doc """
  Reparent a tree on a selected node.
  """
  @spec from_pov(tree :: tree, node :: any) :: {:ok, tree} | {:error, atom}
  def from_pov({root, branches}, node) do
    case path_between({root, branches}, root, node) do
      {:ok, path} ->
        new_root = Enum.at(path, -1)
        new_branches = Enum.map(branches, fn {branch_node, branch_children} ->
          if branch_node == node do
            {new_root, Enum.map(branch_children, fn child -> child end)}
          else
            {branch_node, Enum.map(branch_children, fn child -> child end)}
          end
        end)
        {:ok, {new_root, new_branches}}
      {:error, _} ->
        {:error, :node_not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between({node, children}, from, to) do
    if node == from do
      {:ok, [node]}
    else
      Enum.find_value(children, fn {child_node, child_children} ->
        case path_between({child_node, child_children}, from, to) do
          {:ok, path} -> {:ok, [node | path]}
          {:error, _} -> nil
        end
      end) || {:error, :no_path}
    end
  end
end