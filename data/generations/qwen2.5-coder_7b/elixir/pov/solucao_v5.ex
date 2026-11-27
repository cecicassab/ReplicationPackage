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

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    path_between(tree, from, to, [:root])
  end

  defp path_between({node, branches}, from, to, path) when node == from do
    path_between(branches, from, to, [node | path])
  end

  defp path_between([{node, branches} | rest], from, to, path) do
    case path_between(branches, from, to, [node | path]) do
      {:ok, path} -> {:ok, path}
      _ -> path_between(rest, from, to, path)
    end
  end

  defp path_between([], _from, _to, _path) do
    {:error, :node_not_found}
  end

  defp reorient_tree({node, branches}, path) do
    Enum.reduce(path, {node, []}, fn n, {parent, acc} ->
      {child, rest} = Enum.find(branches, fn {child, _} -> child == n end)
      {child, [{parent, rest} | acc]}
    end)
  end
end