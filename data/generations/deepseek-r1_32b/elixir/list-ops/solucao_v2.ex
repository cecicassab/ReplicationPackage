defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count(l) do
    count_helper(l, 0)
  end

  defp count_helper([], acc) do
    acc
  end

  defp count_helper([_ | t], acc) do
    count_helper(t, acc + 1)
  end

  @spec reverse(list) :: list
  def reverse(l) do
    reverse_helper(l, [])
  end

  defp reverse_helper([], acc) do
    acc
  end

  defp reverse_helper([h | t], acc) do
    reverse_helper(t, [h | acc])
  end

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
    map_helper(l, f)
  end

  defp map_helper([], _f) do
    []
  end

  defp map_helper([h | t], f) do
    [f.(h) | map_helper(t, f)]
  end

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
    filter_helper(l, f)
  end

  defp filter_helper([], _f) do
    []
  end

  defp filter_helper([h | t], f) do
    if f.(h) do
      [h | filter_helper(t, f)]
    else
      filter_helper(t, f)
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
    foldl_helper(l, acc, f)
  end

  defp foldl_helper([], acc, _f) do
    acc
  end

  defp foldl_helper([h | t], acc, f) do
    new_acc = f.(h, acc)
    foldl_helper(t, new_acc, f)
  end

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
    foldr_helper(l, acc, f)
  end

  defp foldr_helper([], acc, _f) do
    acc
  end

  defp foldr_helper([h | t], acc, f) do
    new_acc = foldr_helper(t, acc, f)
    f.(h, new_acc)
  end

  @spec append(list, list) :: list
  def append(a, b) do
    append_helper(a, b)
  end

  defp append_helper([], b) do
    b
  end

  defp append_helper([h | t], b) do
    [h | append_helper(t, b)]
  end

  @spec concat([[any]]) :: [any]
  def concat(ll) do
    concat_helper(ll, [])
  end

  defp concat_helper([], acc) do
    acc
  end

  defp concat_helper([h | t], acc) do
    concat_helper(t, append(acc, h))
  end
end