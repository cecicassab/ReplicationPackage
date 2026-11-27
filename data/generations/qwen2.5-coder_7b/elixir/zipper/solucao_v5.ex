defmodule Zipper do
  @opaque t :: %__MODULE__{
    tree: BinTree.t(),
    path: [{BinTree.t(), BinTree.t() | nil, BinTree.t() | nil}]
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
  def to_tree(%Zipper{tree: tree, path: _path}) do
    tree
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(%Zipper{tree: %BinTree{value: value}, path: _path}) do
    value
  end

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{tree: %BinTree{left: left}, path: path} = zipper) do
    case left do
      nil -> nil
      left -> %Zipper{zipper | tree: left, path: [{zipper.tree, nil, zipper.tree} | path]}
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{tree: %BinTree{right: right}, path: path} = zipper) do
    case right do
      nil -> nil
      right -> %Zipper{zipper | tree: right, path: [{zipper.tree, zipper.tree, nil} | path]}
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}) do
    nil
  end

  def up(%Zipper{path: [{parent, left, right} | rest]}) do
    %Zipper{tree: parent, path: rest}
    |> set_left(left)
    |> set_right(right)
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{tree: %BinTree{value: _value} = tree, path: path} = zipper, value) do
    %Zipper{zipper | tree: %BinTree{tree | value: value}, path: path}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{tree: %BinTree{left: _left} = tree, path: path} = zipper, left) do
    %Zipper{zipper | tree: %BinTree{tree | left: left}, path: path}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{tree: %BinTree{right: _right} = tree, path: path} = zipper, right) do
    %Zipper{zipper | tree: %BinTree{tree | right: right}, path: path}
  end
end