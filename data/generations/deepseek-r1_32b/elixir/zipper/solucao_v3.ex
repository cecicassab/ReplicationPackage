defmodule Zipper do
  defstruct current: nil, path: []

  @doc """
  Get a zipper focused on the root node.
  """
  @spec from_tree(BinTree.t()) :: Zipper.t()
  def from_tree(bin_tree) do
    %Zipper{current: bin_tree, path: []}
  end

  @doc """
  Get the complete tree from a zipper.
  """
  @spec to_tree(Zipper.t()) :: BinTree.t()
  def to_tree(zipper) do
    current = zipper.current
    path = zipper.path
    Enum.reverse(path)
    |> Enum.reduce(current, fn {parent, direction}, acc ->
      if direction == :left do
        %BinTree{parent | left: acc}
      else
        %BinTree{parent | right: acc}
      end
    end)
  end

  @doc """
  Get the value of the focus node.
  """
  @spec value(Zipper.t()) :: any
  def value(zipper) do
    zipper.current.value
  end

  @doc """
  Get the left child of the focus node, if any.
  """
  @spec left(Zipper.t()) :: Zipper.t() | nil
  def left(zipper) do
    current = zipper.current
    if current.left == nil do
      nil
    else
      new_path = zipper.path ++ [{current, :left}]
      %Zipper{current: current.left, path: new_path}
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(zipper) do
    current = zipper.current
    if current.right == nil do
      nil
    else
      new_path = zipper.path ++ [{current, :right}]
      %Zipper{current: current.right, path: new_path}
    end
  end

  @doc """
  Get the parent of the focus node, if any.
  """
  @spec up(Zipper.t()) :: Zipper.t() | nil
  def up(zipper) do
    if zipper.path == [] do
      nil
    else
      path_length = length(zipper.path)
      index = path_length - 1
      {parent, direction} = zipper.path |> Enum.at(index)
      new_parent = if direction == :left do
        %BinTree{parent | left: zipper.current}
      else
        %BinTree{parent | right: zipper.current}
      end
      new_path = zipper.path |> List.delete_at(index)
      %Zipper{current: new_parent, path: new_path}
    end
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(zipper, value) do
    %Zipper{zipper | current: %BinTree{zipper.current | value: value}}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(zipper, left) do
    %Zipper{zipper | current: %BinTree{zipper.current | left: left}}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(zipper, right) do
    %Zipper{zipper | current: %BinTree{zipper.current | right: right}}
  end
end