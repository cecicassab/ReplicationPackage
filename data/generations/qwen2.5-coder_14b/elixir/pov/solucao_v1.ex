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
      {:ok, path} -> {:ok, reorient_tree(tree, path)}
      {:error, _} -> {:error, :node_not_found}
    end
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
            {:ok, Enum.reverse(path_from) ++ Enum.drop(path_to, -1)}
          {:error, _} -> {:error, :to_node_not_found}
        end
      {:error, _} -> {:error, :from_node_not_found}
    end
  end

  defp find_node({node, children}, target) do
    if node == target do
      {:ok, [node]}
    else
      find_in_children(children, target, [node])
    end
  end

  defp find_in_children([], _target, _path), do: {:error, :not_found}

  defp find_in_children([{child_node, child_children} | rest], target, path) do
    case find_node({child_node, child_children}, target) do
      {:ok, child_path} -> {:ok, Enum.reverse(child_path) ++ path}
      {:error, _} -> find_in_children(rest, target, path)
    end
  end

  defp reorient_tree(tree, [node]), do: tree

  defp reorient_tree({node, children}, [node | rest]) do
    {_, new_children} = Enum.split_with(children, fn {child_node, _} -> child_node == hd(rest) end)
    new_child_tree = reorient_tree({hd(rest), []}, tl(rest))
    {node, [{hd(rest), new_children ++ [new_child_tree]}]}
  end
end