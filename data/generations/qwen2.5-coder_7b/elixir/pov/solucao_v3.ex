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
    case path_between(tree, :root, node) do
      {:ok, path} ->
        {:ok, reorient_tree(tree, path)}

      {:error, _} ->
        {:error, :node_not_found}
    end
  end

  defp reorient_tree({root, branches}, path) do
    {_, new_branches} = Enum.reduce(path, {root, []}, fn n, {parent, acc} ->
      {child, rest} = Enum.find(branches, fn {child, _} -> child == n end)
      {child, [{parent, rest} | acc]}
    end)
    {node, new_branches}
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

  defp path_between([{node, children} | rest], from, to, path) do
    if node == from do
      path_between(children, from, to, [node | path])
    else
      case path_between(rest, from, to, path) do
        {:ok, path} ->
          {:ok, path}

        {:error, _} ->
          path_between(children, from, to, [node | path])
      end
    end
  end
end