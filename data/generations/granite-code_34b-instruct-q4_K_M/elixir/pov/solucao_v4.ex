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
    {:ok, reparent(tree, node)}
  end

  @doc """
  Finds a path between two nodes
  """
  @spec path_between(tree :: tree, from :: any, to :: any) :: {:ok, [any]} | {:error, atom}
  def path_between(tree, from, to) do
    {:ok, path_between(tree, from, to, [])}
  end

  defp reparent({root, branches}, node) do
    if root == node do
      {root, branches}
    else
      {root, Enum.map(branches, &reparent(&1, node))}
    end
  end

  defp path_between({root, branches}, from, to, path) do
    if root == from do
      if Enum.member?(branches, {to, []}) do
        path ++ [root, to]
      else
        Enum.reduce_while(branches, {:error, :not_found}, fn branch, _ ->
          case path_between(branch, from, to, path ++ [root]) do
            {:ok, path} -> {:halt, {:ok, path}}
            {:error, :not_found} -> {:cont, {:error, :not_found}}
          end
        end)
      end
    else
      Enum.reduce_while(branches, {:error, :not_found}, fn branch, _ ->
        case path_between(branch, from, to, path) do
          {:ok, path} -> {:halt, {:ok, path}}
          {:error, :not_found} -> {:cont, {:error, :not_found}}
        end
      end)
    end
  end
end