defmodule ListOps do
  # Please don't use any external modules (especially List or Enum) in your
  # implementation. The point of this exercise is to create these basic
  # functions yourself. You may use basic Kernel functions (like `Kernel.+/2`
  # for adding numbers), but please do not use Kernel functions for Lists like
  # `++`, `--`, `hd`, `tl`, `in`, and `length`.

  @spec count(list) :: non_neg_integer
  def count(l) do
    _count(l, 0)
  end

  defp _count([], n), do: n
  defp _count([_ | t], n), do: _count(t, n + 1)

  @spec reverse(list) :: list
  def reverse(l) do
    _reverse(l, [])
  end

  defp _reverse([], l), do: l
  defp _reverse([h | t], l), do: _reverse(t, [h | l])

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
    _map(l, f, [])
  end

  defp _map([], _, l), do: l
  defp _map([h | t], f, l), do: _map(t, f, [f.(h) | l])

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
    _filter(l, f, [])
  end

  defp _filter([], _, l), do: l
  defp _filter([h | t], f, l) do
    if f.(h) do
      _filter(t, f, [h | l])
    else
      _filter(t, f, l)
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
    _foldl(l, acc, f)
  end

  defp _foldl([], a, _), do: a
  defp _foldl([h | t], a, f), do: _foldl(t, f.(h, a), f)

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
    _foldr(l, acc, f)
  end

  defp _foldr([], a, _), do: a
  defp _foldr([h | t], a, f), do: f.(h, _foldr(t, a, f))

  @spec append(list, list) :: list
  def append(a, b) do
    a ++ b
  end

  @spec concat([[any]]) :: [any]
  def concat(ll) do
    _concat(ll, [])
  end

  defp _concat([], l), do: l
  defp _concat([h | t], l), do: _concat(t, l ++ h)
end