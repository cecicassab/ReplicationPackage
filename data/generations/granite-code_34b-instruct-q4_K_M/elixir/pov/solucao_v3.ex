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
      {:ok, {_, branches} = new_root} ->
        {:ok, {new_root, branches}}
      {:error, reason} ->
        {:error, reason}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_path(tree, from, to, [from]) do
      {:ok, path} ->
        {:ok, path}
      {:error, reason} ->
        {:error, reason}
    end
  end

  defp find_node(tree, node) do
    case tree do
      {root, branches} ->
        if root == node do
          {:ok, tree}
        else
          case Enum.find_value(branches, &find_node(&1, node)) do
            nil -> {:error, :node_not_found}
            found -> {:ok, found}
          end
        end
    end
  end

  defp find_path(tree, from, to, path) do
    case tree do
      {root, branches} ->
        if root == to do
          {:ok, path ++ [root]}
        else
          case Enum.find_value(branches, &find_path(&1, from, to, path ++ [root])) do
            nil -> {:error, :path_not_found}
            found -> {:ok, found}
          end
        end
    end
  end
end