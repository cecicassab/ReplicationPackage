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
      {:ok, path} -> {:ok, reparent(tree, path)}
      :error -> {:error, :node_not_found}
    end
  end

  defp find_node({root, children}, target, path \\ []) do
    if root == target do
      {:ok, Enum.reverse([{root, []} | path])}
    else
      case Enum.find_value(children, :error, &find_node(&1, target, [{root, children} | path])) do
        :error -> :error
        path -> {:ok, path}
      end
    end
  end

  defp reparent({root, _}, [{root, _} | _] = path) do
    Enum.reduce(path, {root, []}, fn {parent, siblings}, {new_root, new_children} ->
      {parent, Enum.map(siblings, fn {sib, _} -> {sib, []} end) ++ [{new_root, new_children}]}
    end)
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_path(tree, from, to) do
      {:ok, path} -> {:ok, path}
      :error -> {:error, :path_not_found}
    end
  end

  defp find_path({root, children}, from, to, path \\ []) do
    if root == from do
      case find_to(children, to, [from]) do
        {:ok, path} -> {:ok, path}
        :error -> :error
      end
    else
      case Enum.find_value(children, :error, &find_path(&1, from, to, [root | path])) do
        :error -> :error
        path -> {:ok, path}
      end
    end
  end

  defp find_to(children, to, path) do
    if Enum.any?(children, fn {root, _} -> root == to end) do
      {:ok, Enum.reverse([to | path])}
    else
      Enum.find_value(children, :error, fn {child, grandchildren} ->
        find_to(grandchildren, to, [child | path])
      end)
    end
  end
end