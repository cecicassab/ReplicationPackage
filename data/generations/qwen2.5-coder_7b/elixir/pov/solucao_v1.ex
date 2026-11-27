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
        new_branches = Enum.map(branches, fn {child, sub_branches} ->
          if child == new_root do
            {new_root, Enum.map(sub_branches, fn {grandchild, _} -> {grandchild, []} end)}
          else
            {child, sub_branches}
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
  def path_between({root, branches}, from, to) do
    path_between(branches, from, to, [root])
  end

  defp path_between([], _from, _to, _path) do
    {:error, :no_path}
  end

  defp path_between([{node, sub_branches} | rest], from, to, path) do
    if node == from do
      path_between(sub_branches, from, to, [node | path])
    else
      case path_between(sub_branches, from, to, [node | path]) do
        {:ok, path} -> {:ok, path}
        _ -> path_between(rest, from, to, path)
      end
    end
  end
end