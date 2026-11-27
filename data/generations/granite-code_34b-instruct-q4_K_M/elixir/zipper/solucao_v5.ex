defmodule Zipper do
  @doc """
  Get a zipper focused on the root node.
  """
  @spec from_tree(BinTree.t()) :: Zipper.t()
  def from_tree(bin_tree) do
    %Zipper{tree: bin_tree, focus: bin_tree}
  end

  @doc """
  Get the complete tree from a zipper.
  """
  @spec to_tree(Zipper.t()) :: BinTree.t()
  def to_tree(zipper) do
    zipper.tree
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(zipper) do
    zipper.focus.value
  end

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{focus: %BinTree{left: nil}} = zipper), do: nil

  def left(%Zipper{focus: %BinTree{left: left}} = zipper) do
    %Zipper{zipper | focus: left}
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{focus: %BinTree{right: nil}} = zipper), do: nil

  def right(%Zipper{focus: %BinTree{right: right}} = zipper) do
    %Zipper{zipper | focus: right}
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{focus: %BinTree{parent: nil}} = zipper), do: nil

  def up(%Zipper{tree: tree, focus: %BinTree{parent: parent}} = zipper) do
    %Zipper{zipper | tree: tree, focus: parent}
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{focus: focus} = zipper, value) do
    %Zipper{zipper | focus: %BinTree{focus | value: value}}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{focus: focus} = zipper, left) do
    %Zipper{zipper | focus: %BinTree{focus | left: left}}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{focus: focus} = zipper, right) do
    %Zipper{zipper | focus: %BinTree{focus | right: right}}
  end
end