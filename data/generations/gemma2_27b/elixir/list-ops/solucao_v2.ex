defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count(l) do
    count_helper(l, 0)
  end

  defp count_helper([], acc), do: acc
  defp count_helper([_ | tail], acc), do: count_helper(tail, acc + 1)

  @spec reverse(list) :: list
  def reverse(l) do
    reverse_helper(l, [])
  end

  defp reverse_helper([], acc), do: acc
  defp reverse_helper([h | t], acc), do: reverse_helper(t, [h | acc])

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
    map_helper(l, f, [])
  end

  defp map_helper([], _, acc), do: reverse(acc)
  defp map_helper([h | t], f, acc), do: map_helper(t, f, [f.(h) | acc])

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
    filter_helper(l, f, [])
  end

  defp filter_helper([], _, acc), do: acc
  defp filter_helper([h | t], f, acc) do
    if f.(h) do
      filter_helper(t, f, [h | acc])
    else
      filter_helper(t, f, acc)
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
    foldl_helper(l, acc, f)
  end

  defp foldl_helper([], acc, _), do: acc
  defp foldl_helper([h | t], acc, f), do: foldl_helper(t, f.(h, acc), f)

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
    foldr_helper(l, acc, f)
  end

  defp foldr_helper([], acc, _), do: acc
  defp foldr_helper([h | t], acc, f), do: f.(h, foldr_helper(t, acc, f))

  @spec append(list, list) :: list
  def append(a, b) do
    append_helper(a, b, [])
  end

  defp append_helper([], b, acc), do: reverse(b ++ acc)
  defp append_helper([h | t], b, acc), do: append_helper(t, b, [h | acc])

  @spec concat([[any]]) :: [any]
  def concat(ll) do
    concat_helper(ll, [])
  end

  defp concat_helper([], acc), do: acc
  defp concat_helper([h | t], acc), do: concat_helper(t, append(acc, h))
end