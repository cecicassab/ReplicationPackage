defmodule RobotSimulator do
  @type robot() :: any()
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    { direction, position }
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    { direction, position } = robot
    Enum.each(String.graphemes(instructions), fn(instruction) ->
      case instruction do
        "R" -> direction = turn_right(direction)
        "L" -> direction = turn_left(direction)
        "A" -> position = advance(position, direction)
      end
    end)
    { direction, position }
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction(robot) do
    { direction, _ } = robot
    direction
  end

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position(robot) do
    { _, position } = robot
    position
  end

  defp turn_right(:north), do: :east
  defp turn_right(:east), do: :south
  defp turn_right(:south), do: :west
  defp turn_right(:west), do: :north

  defp turn_left(:north), do: :west
  defp turn_left(:west), do: :south
  defp turn_left(:south), do: :east
  defp turn_left(:east), do: :north

  defp advance({x, y}, :north), do: {x, y + 1}
  defp advance({x, y}, :south), do: {x, y - 1}
  defp advance({x, y}, :east), do: {x + 1, y}
  defp advance({x, y}, :west), do: {x - 1, y}
end