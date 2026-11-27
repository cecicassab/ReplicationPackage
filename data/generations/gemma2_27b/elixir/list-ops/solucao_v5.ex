defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count(l) do
    count_acc(l, 0)
  end

  defp count_acc([], acc), do: acc
  defp count_acc([_ | t], acc), do: count_acc(t, acc + 1)

  @spec reverse(list) :: list
  def reverse(l) do
    reverse_acc(l, [])
  end

  defp reverse_acc([], acc), do: acc
  defp reverse_acc([h | t], acc), do: reverse_acc(t, [h | acc])

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
    map_acc(l, f, [])
  end

  defp map_acc([], _, acc), do: reverse(acc)
  defp map_acc([h | t], f, acc), do: map_acc(t, f, [f.(h) | acc])

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
    filter_acc(l, f, [])
  end

  defp filter_acc([], _, acc), do: acc
  defp filter_acc([h | t], f, acc) do
    if f.(h) do
      filter_acc(t, f, [h | acc])
    else
      filter_acc(t, f, acc)
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
    foldl_acc(l, acc, f)
  end

  defp foldl_acc([], acc, _), do: acc
  defp foldl_acc([h | t], acc, f), do: foldl_acc(t, f.(h, acc), f)

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
    foldr_acc(l, acc, f)
  end

  defp foldr_acc([], acc, _), do: acc
  defp foldr_acc([h | t], acc, f), do: f.(h, foldr_acc(t, acc, f))

  @spec append(list, list) :: list
  def append(a, b) do
    append_acc(a, b, [])
  end

  defp append_acc([], b, acc), do: reverse(b ++ acc)
  defp append_acc([h | t], b, acc), do: append_acc(t, b, [h | acc])

  @spec concat([[any]]) :: [any]
  def concat(ll) do
    concat_acc(ll, [])
  end

  defp concat_acc([], acc), do: acc
  defp concat_acc([h | t], acc), do: concat_acc(t, append(acc, h))
end