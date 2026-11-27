defmodule BinTree do
  @moduledoc """
  A binary tree node.
  """
  defstruct value: nil, left: nil, right: nil
end

defmodule Zipper do
  defstruct tree: nil, path: []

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
  def to_tree(%Zipper{tree: tree, path: []}) do
    tree
  end
  def to_tree(%Zipper{tree: tree, path: path}) do
    to_tree(%Zipper{tree: tree, path: Enum.drop(path, 1)})
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(%Zipper{tree: %BinTree{value: value}}) do
    value
  end

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{tree: %BinTree{left: nil}}) do
    nil
  end
  def left(%Zipper{tree: %BinTree{left: left}, path: path} = zipper) do
    %Zipper{tree: left, path: [{:left, zipper.tree} | path]}
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{tree: %BinTree{right: nil}}) do
    nil
  end
  def right(%Zipper{tree: %BinTree{right: right}, path: path} = zipper) do
    %Zipper{tree: right, path: [{:right, zipper.tree} | path]}
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}) do
    nil
  end
  def up(%Zipper{tree: tree, path: [{direction, parent} | rest]}) do
    new_tree =
      case direction do
        :left -> %BinTree{parent | left: tree}
        :right -> %BinTree{parent | right: tree}
      end

    %Zipper{tree: new_tree, path: rest}
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{tree: %BinTree{} = tree} = zipper, value) do
    %Zipper{zipper | tree: %BinTree{tree | value: value}}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{tree: %BinTree{} = tree} = zipper, left) do
    %Zipper{zipper | tree: %BinTree{tree | left: left}}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{tree: %BinTree{} = tree} = zipper, right) do
    %Zipper{zipper | tree: %BinTree{tree | right: right}}
  end
end