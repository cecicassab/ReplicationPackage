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
      {:ok, path} ->
        {:ok, reparent(tree, path)}
      {:error, :not_found} ->
        {:error, :not_found}
    end
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    case find_node(tree, to) do
      {:ok, path} ->
        case find_node(tree, from) do
          {:ok, from_path} ->
            {:ok, Enum.reverse(from_path) ++ Enum.drop(path, 1))
          {:error, :not_found} ->
            {:error, :not_found}
        end
      {:error, :not_found} ->
        {:error, :not_found}
    end
  end

  defp find_node({node, children}, target) do
    if node == target do
      {:ok, []}
    else
      case Enum.find(children, fn child ->
        case find_node(child, target) do
          {:ok, path} -> true
          {:error, _} -> false
        end
      end) do
        nil -> {:error, :not_found}
        child ->
          case find_node(child, target) do
            {:ok, path} -> {:ok, [node | path]}
            {:error, _} -> {:error, :not_found}
          end
      end
    end
  end

  defp reparent(tree, path) do
    Enum.reduce(Enum.reverse(path), tree, fn node, acc ->
      {parent, children} = acc
      new_children = Enum.reject(children, fn child -> child == {node, []} end)
      {node, new_children ++ [acc]}
    end)
  end
end