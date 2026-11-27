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
    Enum.reduce(zipper.path, zipper.current, fn {parent, direction}, acc ->
      case direction do
        :left ->
          %BinTree{parent | left: acc}
        :right ->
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
    if zipper.current.left == nil do
      nil
    else
      new_path = [ {zipper.current, :left} ] ++ zipper.path
      %Zipper{current: zipper.current.left, path: new_path}
    end
  end

  @doc """
  Get the right child of the focus node, if any.
  """
  @spec right(Zipper.t()) :: Zipper.t() | nil
  def right(zipper) do
    if zipper.current.right == nil do
      nil
    else
      new_path = [ {zipper.current, :right} ] ++ zipper.path
      %Zipper{current: zipper.current.right, path: new_path}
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
      {parent, _} = List.first(zipper.path)
      new_path = List.rest(zipper.path, 1)
      %Zipper{current: parent, path: new_path}
    end
  end

  @doc """
  Set the value of the focus node.
  """
  @spec set_value(Zipper.t(), any) :: Zipper.t()
  def set_value(zipper, value) do
    new_current = %BinTree{zipper.current | value: value}
    %Zipper{zipper | current: new_current}
  end

  @doc """
  Replace the left child tree of the focus node.
  """
  @spec set_left(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_left(zipper, left) do
    new_current = %BinTree{zipper.current | left: left}
    %Zipper{zipper | current: new_current}
  end

  @doc """
  Replace the right child tree of the focus node.
  """
  @spec set_right(Zipper.t(), BinTree.t() | nil) :: Zipper.t()
  def set_right(zipper, right) do
    new_current = %BinTree{zipper.current | right: right}
    %Zipper{zipper | current: new_current}
  end
end