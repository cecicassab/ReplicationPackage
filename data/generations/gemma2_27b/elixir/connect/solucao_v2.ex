defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    Enum.each(board, fn row ->
      if String.contains?(row, "O" <> String.duplicate(".", String.length(row) - 2) <> "O") do
        :O
      end
    end)

    Enum.each(board, fn row ->
      if String.contains?(row, "X" <> String.duplicate(".", String.length(row) - 2) <> "X") do
        :X
      end
    end)

    :none
  end
end