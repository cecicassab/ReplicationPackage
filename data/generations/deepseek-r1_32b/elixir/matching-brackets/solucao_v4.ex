defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    closing_map = %{
      ')' => '(', 
      '}' => '{', 
      ']' => '['
    }

    result = Enum.reduce(str, {:ok, []}, fn char, acc ->
      case acc do
        {:error, _} ->
          acc
        {:ok, stack} ->
          if char in ['(', '{', '['] do
            {:ok, [char | stack]}
          else
            if Map.has_key?(closing_map, char) do
              if stack == [] do
                {:error, :mismatch}
              else
                expected = Map.get(closing_map, char)
                actual = List.first(stack)
                if actual != expected do
                  {:error, :mismatch}
                else
                  {:ok, List.rest(stack)}
                end
              end
            else
              {:ok, stack}
            end
          end
      end
    end)

    case result do
      {:ok, []} -> true
      _ -> false
    end
  end
end