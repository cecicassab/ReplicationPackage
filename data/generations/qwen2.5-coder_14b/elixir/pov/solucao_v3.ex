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
    case find_path(tree, node) do
      {:ok, path} -> {:ok, reorient_tree(tree, path)}
      {:error, _} -> {:error, :node_not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_path(tree, from) do
      {:ok, path_from} ->
        case find_path({from, []}, to) do
          {:ok, path_to} -> {:ok, Enum.reverse(path_from) ++ path_to}
          {:error, _} -> {:error, :to_node_not_found}
        end
      {:error, _} -> {:error, :from_node_not_found}
    end
  end

  defp find_path({current_node, children}, target_node) do
    if current_node == target_node do
      {:ok, [current_node]}
    else
      find_path_in_children(children, target_node, [current_node])
    end
  end

  defp find_path_in_children([], _target_node, _path), do: {:error, :node_not_found}

  defp find_path_in_children([child | rest], target_node, path) do
    case find_path(child, target_node) do
      {:ok, path_to_target} -> {:ok, Enum.reverse(path_to_target) ++ path}
      {:error, _} -> find_path_in_children(rest, target_node, path)
    end
  end

  defp reorient_tree(tree, [node]), do: tree

  defp reorient_tree({current_node, children}, [node | rest]) do
    case Enum.find(children, fn {child_node, _} -> child_node == node end) do
      {^node, child_children} ->
        {node, [{current_node, Enum.filter(children, fn {child_node, _} -> child_node != node end)} | child_children]}
      _ -> {:error, :node_not_found}
    end
  end
end