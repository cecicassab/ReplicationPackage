defmodule Connect do
  @doc """
  Calculates the winner (if any) of a board
  """
  @spec result_for([String.t()]) :: :none | :X | :O
  def result_for(board) do
    Enum.each(board, fn row ->
      case String.split(row, "") do
        ["O" | _] = row_split ->
          if Enum.all?(row_split, fn cell -> cell == "O" end) do
            :O
          end
        ["X" | _] = row_split ->
          if Enum.all?(row_split, fn cell -> cell == "X" end) do
            :X
          end
        _ ->
          :none
      end
    end)
    :none
  end
end