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
  def left(%Zipper{tree: %BinTree{left: left}, path: path}) do
    %Zipper{tree: left, path: [{:left, path}]}
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{tree: %BinTree{right: right}, path: path}) do
    %Zipper{tree: right, path: [{:right, path}]}
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}), do: nil
  def up(%Zipper{path: [{:left, parent_path} | rest]}), do: %Zipper{tree: Enum.at(parent_path, 0), path: parent_path}
  def up(%Zipper{path: [{:right, parent_path} | rest]}), do: %Zipper{tree: Enum.at(parent_path, 0), path: parent_path}

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{tree: %BinTree{value: _} = tree}, value) do
    %Zipper{tree: %BinTree{tree | value: value}, path: []}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{tree: %BinTree{left: _} = tree}, left) do
    %Zipper{tree: %BinTree{tree | left: left}, path: []}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{tree: %BinTree{right: _} = tree}, right) do
    %Zipper{tree: %BinTree{tree | right: right}, path: []}
  end
end