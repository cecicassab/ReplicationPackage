defmodule Zipper do
  defstruct [:node, :path]

  @doc """
  Get a zipper focused on the root node.
  """
  @spec from_tree(BinTree.t()) :: Zipper.t()
  def from_tree(bin_tree) do
    %Zipper{node: bin_tree, path: []}
  end

  @doc """
  Get the complete tree from a zipper.
  """
  @spec to_tree(Zipper.t()) :: BinTree.t()
  def to_tree(zipper) do
    current = zipper.node
    Enum.reverse(zipper.path)
    |> Enum.reduce(current, fn {parent, side, other_child}, current ->
      if side == :left do
        %BinTree{parent | left: current, right: other_child}
      else
        %BinTree{parent | left: other_child, right: current}
      end
    end)
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(zipper) do
    zipper.node.value
  end

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(zipper) do
    if zipper.node.left do
      new_path = zipper.path ++ [{zipper.node, :left, zipper.node.right}]
      %Zipper{node: zipper.node.left, path: new_path}
    else
      nil
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(zipper) do
    if zipper.node.right do
      new_path = zipper.path ++ [{zipper.node, :right, zipper.node.left}]
      %Zipper{node: zipper.node.right, path: new_path}
    else
      nil
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(zipper) do
    if zipper.path != [] do
      {parent, side, other_child} = List.last(zipper.path)
      new_path = List.delete_at(zipper.path, -1)
      %Zipper{node: parent, path: new_path}
    else
      nil
    end
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(zipper, value) do
    new_node = %BinTree{zipper.node | value: value}
    %Zipper{zipper | node: new_node}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(zipper, left) do
    new_node = %BinTree{zipper.node | left: left}
    %Zipper{zipper | node: new_node}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(zipper, right) do
    new_node = %BinTree{zipper.node | right: right}
    %Zipper{zipper | node: new_node}
  end
end