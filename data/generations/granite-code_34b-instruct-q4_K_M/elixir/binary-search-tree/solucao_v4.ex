defmodule BinarySearchTree do
  @type bst_node :: %{data: any, left: bst_node | nil, right: bst_node | nil}

  @doc """
  Create a new Binary Search Tree with root's value as the given 'data'
  """
  @spec new(any) :: bst_node
  def new(data) do
    %{data: data, left: nil, right: nil}
  end

  @doc """
  Creates and inserts a node with its value as 'data' into the tree.
  """
  @spec insert(bst_node, any) :: bst_node
  def insert(tree, data) do
    insert_node(tree, %{data: data, left: nil, right: nil})
  end

  defp insert_node(nil, node), do: node

  defp insert_node(%{data: data} = tree, %{data: data}) = node, do: node

  defp insert_node(%{data: data} = tree, node) when data > node.data do
    %{tree | left: insert_node(tree.left, node)}
  end

  defp insert_node(%{data: data} = tree, node) when data < node.data do
    %{tree | right: insert_node(tree.right, node)}
  end

  @doc """
  Traverses the Binary Search Tree in order and returns a list of each node's data.
  """
  @spec in_order(bst_node) :: [any]
  def in_order(tree) do
    in_order_walk(tree, [])
  end

  defp in_order_walk(nil, acc), do: acc

  defp in_order_walk(tree, acc) do
    in_order_walk(tree.left, [tree.data | in_order_walk(tree.right, acc)])
  end
end