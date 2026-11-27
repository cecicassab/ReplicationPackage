defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count([]) do
    0
  end

  def count([_ | tail]) do
    1 + count(tail)
  end

  @spec reverse(list) :: list
  def reverse(l) do
    reverse(l, [])
  end

  defp reverse([], acc) do
    acc
  end

  defp reverse([head | tail], acc) do
    reverse(tail, [head | acc])
  end

  @spec map(list, (any -> any)) :: list
  def map([], _f) do
    []
  end

  def map([head | tail], f) do
    [f.(head) | map(tail, f)]
  end

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter([], _f) do
    []
  end

  def filter([head | tail], f) do
    if f.(head) do
      [head | filter(tail, f)]
    else
      filter(tail, f)
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl([], acc, _f) do
    acc
  end

  def foldl([head | tail], acc, f) do
    new_acc = f.(head, acc)
    foldl(tail, new_acc, f)
  end

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr([], acc, _f) do
    acc
  end

  def foldr([head | tail], acc, f) do
    f.(head, foldr(tail, acc, f))
  end

  @spec append(list, list) :: list
  def append([], b) do
    b
  end

  def append([head | tail], b) do
    [head | append(tail, b)]
  end

  @spec concat([[any]]) :: [any]
  def concat([]) do
    []
  end

  def concat([h | t]) do
    append(h, concat(t))
  end
end