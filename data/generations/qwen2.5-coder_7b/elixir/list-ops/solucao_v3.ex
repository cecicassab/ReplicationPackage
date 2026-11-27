defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count(l), do: foldl(l, 0, fn _, acc -> acc + 1 end)

  @spec reverse(list) :: list
  def reverse(l), do: foldl(l, [], fn x, acc -> [x | acc] end)

  @spec map(list, (any -> any)) :: list
  def map(l, f), do: foldr(l, [], fn x, acc -> [f.(x) | acc] end)

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f), do: foldr(l, [], fn x, acc -> if f.(x), do: [x | acc], else: acc end)

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl([], acc, _f), do: acc
  def foldl([h | t], acc, f), do: foldl(t, f.(h, acc), f)

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr([], acc, _f), do: acc
  def foldr([h | t], acc, f), do: f.(h, foldr(t, acc, f))

  @spec append(list, list) :: list
  def append(a, b), do: foldr(a, b, fn x, acc -> [x | acc] end)

  @spec concat([[any]]) :: [any]
  def concat(ll), do: foldr(ll, [], fn x, acc -> append(x, acc) end)
end