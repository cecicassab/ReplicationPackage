defmodule ListOps do
  @spec count(list) :: non_neg_integer
  def count(l) do
    case l do
      [] -> 0
      [h | t] -> 1 + count(t)
    end
  end

  @spec reverse(list) :: list
  def reverse(l) do
    case l do
      [] -> []
      [h | t] -> append(reverse(t), [h])
    end
  end

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
    case l do
      [] -> []
      [h | t] -> [f.(h) | map(t, f)]
    end
  end

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
    case l do
      [] -> []
      [h | t] ->
        if f.(h) do
          [h | filter(t, f)]
        else
          filter(t, f)
        end
    end
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
    case l do
      [] -> acc
      [h | t] -> foldl(t, f.(h, acc), f)
    end
  end

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
    case l do
      [] -> acc
      [h | t] -> f.(h, foldr(t, acc, f))
    end
  end

  @spec append(list, list) :: list
  def append(a, b) do
    case a do
      [] -> b
      [h | t] -> [h | append(t, b)]
    end
  end

  @spec concat([[any]]) :: [any]
  def concat(ll) do
    case ll do
      [] -> []
      [h | t] -> append(h, concat(t))
    end
  end
end