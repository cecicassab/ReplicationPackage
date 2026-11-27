defmodule Zipper do
  @opaque t :: %__MODULE__{
    tree: BinTree.t(),
    path: [{BinTree.t(), :left | :right} | nil]
  }

  defstruct [:tree, :path]

  @doc """
  Get a zipper focused on the root node.
  """
  @spec from_tree(BinTree.t()) :: Zipper.t()
  def from_tree(bin_tree) do
    %Zipper{tree: bin_tree, path: []}
  end

  @doc """
  Get the complete tree from a zipper.
  """
  @spec to_tree(Zipper.t()) :: BinTree.t()
  def to_tree(%Zipper{tree: tree}), do: tree

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(%Zipper{tree: %BinTree{value: value}}), do: value

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{tree: %BinTree{left: left}, path: path} = zipper) do
    case left do
      nil -> nil
      left -> %Zipper{zipper | tree: left, path: [{zipper.tree, :left} | path]}
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{tree: %BinTree{right: right}, path: path} = zipper) do
    case right do
      nil -> nil
      right -> %Zipper{zipper | tree: right, path: [{zipper.tree, :right} | path]}
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}), do: nil
  def up(%Zipper{path: [{parent, direction} | rest], tree: _tree} = zipper) do
    parent = case direction do
      :left -> %BinTree{parent | left: zipper.tree}
      :right -> %BinTree{parent | right: zipper.tree}
    end
    %Zipper{zipper | tree: parent, path: rest}
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{tree: %BinTree{value: _value} = tree} = zipper, value) do
    %Zipper{zipper | tree: %BinTree{tree | value: value}}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{tree: %BinTree{left: _left} = tree} = zipper, left) do
    %Zipper{zipper | tree: %BinTree{tree | left: left}}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{tree: %BinTree{right: _right} = tree} = zipper, right) do
    %Zipper{zipper | tree: %BinTree{tree | right: right}}
  end
end