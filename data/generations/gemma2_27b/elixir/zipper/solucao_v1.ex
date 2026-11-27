defmodule Zipper do
  defstruct [:focus, :path]

  @doc """
  Get a zipper focused on the root node.
  """
  @spec from_tree(BinTree.t()) :: Zipper.t()
  def from_tree(bin_tree) do
    %Zipper{focus: bin_tree, path: []}
  end

  @doc """
  Get the complete tree from a zipper.
  """
  @spec to_tree(Zipper.t()) :: BinTree.t()
  def to_tree(%Zipper{focus: focus, path: path}), do: to_tree(focus, path)

  defp to_tree(tree, []), do: tree
  defp to_tree(tree, [{:left, child} | path]), do: to_tree(%BinTree{value: tree.value, left: child, right: tree.right}, path)
  defp to_tree(tree, [{:right, child} | path]), do: to_tree(%BinTree{value: tree.value, left: tree.left, right: child}, path)

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(%Zipper{focus: %BinTree{value: value}}), do: value

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(%Zipper{focus: %BinTree{left: left}}) do
    if left do
      %Zipper{focus: left, path: [:left | %Zipper{focus: focus, path: path}.path]}
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(%Zipper{focus: %BinTree{right: right}}) do
    if right do
      %Zipper{focus: right, path: [:right | %Zipper{focus: focus, path: path}.path]}
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(%Zipper{path: []}), do: nil
  def up(%Zipper{focus: focus, path: [{:left, _} | path]}) do
    %Zipper{focus: %BinTree{value: focus.value, left: nil, right: focus.right}, path: path}
  end
  def up(%Zipper{focus: focus, path: [{:right, _} | path]}) do
    %Zipper{focus: %BinTree{value: focus.value, left: focus.left, right: nil}, path: path}
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(%Zipper{focus: focus} = zipper, value) do
    %Zipper{focus: %BinTree{value: value, left: focus.left, right: focus.right}, path: zipper.path}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(%Zipper{focus: focus} = zipper, left) do
    %Zipper{focus: %BinTree{value: focus.value, left: left, right: focus.right}, path: zipper.path}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(%Zipper{focus: focus} = zipper, right) do
    %Zipper{focus: %BinTree{value: focus.value, left: focus.left, right: right}, path: zipper.path}
  end
end