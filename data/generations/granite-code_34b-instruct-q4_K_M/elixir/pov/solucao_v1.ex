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
      {:ok, node} ->
        {:ok, reparent(tree, node)}
      {:error, _} ->
        {:error, :node_not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_node(tree, from) do
      {:ok, from_node} ->
        case find_node(tree, to) do
          {:ok, to_node} ->
            {:ok, find_path(tree, from_node, to_node)}
          {:error, _} ->
            {:error, :to_node_not_found}
        end
      {:error, _} ->
        {:error, :from_node_not_found}
    end
  end

  defp find_node(tree, node) do
    case tree do
      {n, _} when n == node ->
        {:ok, tree}
      {_, branches} ->
        find_in_branches(branches, node)
    end
  end

  defp find_in_branches(branches, node) do
    Enum.find_value(branches, fn branch ->
      case find_node(branch, node) do
        {:ok, _} = result ->
          result
        {:error, _} ->
          false
      end
    end)
  end

  defp reparent(tree, node) do
    {_, branches} = tree
    {node, branches}
  end

  defp find_path(tree, from, to) do
    case tree do
      {n, _} when n == from ->
        [from]
      {_, branches} ->
        find_in_branches_path(branches, from, to)
    end
  end

  defp find_in_branches_path(branches, from, to) do
    Enum.find_value(branches, fn branch ->
      case find_path(branch, from, to) do
        [from | _] = path ->
          path
        _ ->
          false
      end
    end)
  end
end