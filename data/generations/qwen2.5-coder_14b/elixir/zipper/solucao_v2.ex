defmodule Zipper do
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
  def to_tree(%Zipper{tree: tree, path: []}), do: tree

  def to_tree(%Zipper{tree: tree, path: [{parent, side} | rest]}) do
    new_tree =
      case side do
        :left -> %{parent | left: tree}
        :right -> %{parent | right: tree}
      end

    to_tree(%Zipper{tree: new_tree, path: rest})
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(%Zipper{tree: tree}), do: tree.value

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{tree: tree, path: path}) do
    if tree.left do
      %Zipper{tree: tree.left, path: [{tree, :left} | path]}
    else
      nil
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{tree: tree, path: path}) do
    if tree.right do
      %Zipper{tree: tree.right, path: [{tree, :right} | path]}
    else
      nil
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}), do: nil

  def up(%Zipper{tree: tree, path: [{parent, _side} | rest]}) do
    %Zipper{tree: parent, path: rest}
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{tree: tree, path: path}, value) do
    %Zipper{tree: %{tree | value: value}, path: path}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{tree: tree, path: path}, left) do
    %Zipper{tree: %{tree | left: left}, path: path}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{tree: tree, path: path}, right) do
    %Zipper{tree: %{tree | right: right}, path: path}
  end
end