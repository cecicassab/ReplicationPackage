### User:
You are a Software Engineer specialized in ELIXIR. You rigorously adopt the Functional paradigm.

Solve the following programming challenge:

--- INSTRUCTIONS ---
# Instructions

Implement basic list operations.

In functional languages list operations like `length`, `map`, and `reduce` are very common.
Implement a series of basic list operations, without using existing functions.

The precise number and names of the operations to be implemented will be track dependent to avoid conflicts with existing names, but the general operations you will implement include:

- `append` (_given two lists, add all items in the second list to the end of the first list_);
- `concatenate` (_given a series of lists, combine all items in all lists into one flattened list_);
- `filter` (_given a predicate and a list, return the list of all items for which `predicate(item)` is True_);
- `length` (_given a list, return the total number of items within it_);
- `map` (_given a function and a list, return the list of the results of applying `function(item)` on all items_);
- `foldl` (_given a function, a list, and initial accumulator, fold (reduce) each item into the accumulator from the left_);
- `foldr` (_given a function, a list, and an initial accumulator, fold (reduce) each item into the accumulator from the right_);
- `reverse` (_given a list, return a list with all the original items, but in reversed order_).

Note, the ordering in which arguments are passed to the fold functions (`foldl`, `foldr`) is significant.

# Instructions append

## Elixir-specific changes

The above description of this exercise is shared between all Exercism tracks.

To be consistent with Elixir's standard library, the functions used by `foldl` and `foldr` should take the item as the first argument, and the accumulator as the second.

Additionally, in order not to conflict with the automatically imported function `Kernel.length/1`, the function counting the length will be named `count` instead.

## Slow tests

One or several of the tests of this exercise have been tagged as `:slow`, because they might take a long time to finish. For this reason, they will not be run on the platform by the automated test runner. If you are solving this exercise directly on the platform in the web editor, you might want to consider downloading this exercise to your machine instead. This will allow you to run all the tests and check the efficiency of your solution.

--- END OF INSTRUCTIONS ---

--- STARTER CODE / REQUIRED SIGNATURE ---
defmodule ListOps do
  # Please don't use any external modules (especially List or Enum) in your
  # implementation. The point of this exercise is to create these basic
  # functions yourself. You may use basic Kernel functions (like `Kernel.+/2`
  # for adding numbers), but please do not use Kernel functions for Lists like
  # `++`, `--`, `hd`, `tl`, `in`, and `length`.

  @spec count(list) :: non_neg_integer
  def count(l) do
  end

  @spec reverse(list) :: list
  def reverse(l) do
  end

  @spec map(list, (any -> any)) :: list
  def map(l, f) do
  end

  @spec filter(list, (any -> as_boolean(term))) :: list
  def filter(l, f) do
  end

  @type acc :: any
  @spec foldl(list, acc, (any, acc -> acc)) :: acc
  def foldl(l, acc, f) do
  end

  @spec foldr(list, acc, (any, acc -> acc)) :: acc
  def foldr(l, acc, f) do
  end

  @spec append(list, list) :: list
  def append(a, b) do
  end

  @spec concat([[any]]) :: [any]
  def concat(ll) do
  end
end

--- END OF STARTER CODE ---

CRITICAL: You MUST keep the exact function/class/method names and parameters from the starter code above.

Strict rules for your answer:
1. Return ONLY the implementation code inside ```elixir ... ```.
2. Do NOT change function/class signatures specified in the starter code.
3. Don't write any explanation, introduction, or text outside the block of code.



def count([]), do: 0
def count([_ | t]), do: 1 + count(t)

def reverse(l), do: reverse(l, [])
def reverse([], l), do: l
def reverse([h | t], l), do: reverse(t, [h | l])

def map(l, f), do: map(l, f, [])
def map([], _, l), do: l
def map([h | t], f, l), do: map(t, f, [f.(h) | l])

def filter(l, f), do: filter(l, f, [])
def filter([], _, l), do: l
def filter([h | t], f, l), do: filter(t, f, if(f.(h), do: [h | l], else: l))

def foldl(l, acc, f), do: foldl(l, acc, f, acc)
def foldl([], _, _, acc), do: acc
def foldl([h | t], acc, f, acc2), do: foldl(t, acc, f, f.(h, acc2))

def foldr(l, acc, f), do: foldr(l, acc, f, acc)
def foldr([], _, _, acc), do: acc
def foldr([h | t], acc, f, acc2), do: f.(h, foldr(t, acc, f, acc2))

def append(a, b), do: a ++ b

def concat(ll), do: concat(ll, [])
def concat([], l), do: l
def concat([h | t], l), do: concat(t, l ++ h)