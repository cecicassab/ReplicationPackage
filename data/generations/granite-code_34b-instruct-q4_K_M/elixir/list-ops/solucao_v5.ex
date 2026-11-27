defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count([]), do: 0
  def count([_ | t]), do: 1 + count(t)

  @spec reverse(list) :: list
  def reverse(l), do: reverse(l, [])
  defp reverse([], l), do: l
  defp reverse([h | t], l), do: reverse(t, [h | l])

  @spec map(list, (any -> any)) :: list
  def map(l, f), do: map(l, f, [])
  defp map([], _, l), do: l
  defp map([h | t], f, l), do: map(t, f, [f.(h) | l])

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f), do: filter(l, f, [])
  defp filter([], _, l), do: l
  defp filter([h | t], f, l) do
    if f.(h), do: filter(t, f, [h | l]), else: filter(t, f, l)
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f), do: foldl(l, acc, f, acc)
  defp foldl([], _, _, acc), do: acc
  defp foldl([h | t], acc, f, a), do: foldl(t, acc, f, f.(h, a))

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f), do: foldr(l, acc, f, acc)
  defp foldr([], _, _, acc), do: acc
  defp foldr([h | t], acc, f, a), do: f.(h, foldr(t, acc, f, a))

  @spec append(list, list) :: list
  def append(a, b), do: append(a, b, [])
  defp append([], b, l), do: l ++ b
  defp append([h | t], b, l), do: append(t, b, [h | l])

  @spec concat([[any]]) :: [any]
  def concat(ll), do: concat(ll, [])
  defp concat([], l), do: l
  defp concat([h | t], l), do: concat(t, l ++ h)
end