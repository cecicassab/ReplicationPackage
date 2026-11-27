defmodule BinarySearchTree do
  @type bst_node :: %{data: any, left: bst_node | nil, right: bst_node | nil}

  def new(data) do
    %{data: data, left: nil, right: nil}
  end

  def insert(tree, data) do
    if data <= tree.data do
      if tree.left == nil do
        %{tree | left: new(data)}
      else
        left = insert(tree.left, data)
        %{tree | left: left}
      end
    else
      if tree.right == nil do
        %{tree | right: new(data)}
      else
        right = insert(tree.right, data)
        %{tree | right: right}
      end
    end
  end

  def in_order(nil) do
    []
  end

  def in_order(tree) do
    in_order(tree.left) ++ [tree.data] ++ in_order(tree.right)
  end
end