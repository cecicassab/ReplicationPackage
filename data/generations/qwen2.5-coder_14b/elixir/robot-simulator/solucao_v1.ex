defmodule RobotSimulator do
  @type robot() :: %{direction: direction(), position: position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    case {direction, position} do
      {nil, nil} -> {:error, "Invalid direction and position"}
      {nil, _} -> {:error, "Invalid direction"}
      {_, nil} -> {:error, "Invalid position"}
      {dir, pos} when dir in [:north, :east, :south, :west] and is_tuple(pos) and tuple_size(pos) == 2 ->
        %{direction: dir, position: pos}
      _ -> {:error, "Invalid input"}
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    instructions
    |> String.upcase()
    |> String.graphemes()
    |> Enum.reduce(robot, fn
      "R", %{direction: dir, position: pos} -> %{direction: turn_right(dir), position: pos}
      "L", %{direction: dir, position: pos} -> %{direction: turn_left(dir), position: pos}
      "A", %{direction: dir, position: {x, y}} -> %{direction: dir, position: advance(dir, {x, y})}
      _, _ -> {:error, "Invalid instruction"}
    end)
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction(%{direction: dir}), do: dir

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position(%{position: pos}), do: pos

  defp turn_right(:north), do: :east
  defp turn_right(:east), do: :south
  defp turn_right(:south), do: :west
  defp turn_right(:west), do: :north

  defp turn_left(:north), do: :west
  defp turn_left(:west), do: :south
  defp turn_left(:south), do: :east
  defp turn_left(:east), do: :north

  defp advance(:north, {x, y}), do: {x, y + 1}
  defp advance(:east, {x, y}), do: {x + 1, y}
  defp advance(:south, {x, y}), do: {x, y - 1}
  defp advance(:west, {x, y}), do: {x - 1, y}
end