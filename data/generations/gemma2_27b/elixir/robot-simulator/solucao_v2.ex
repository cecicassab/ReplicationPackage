defmodule RobotSimulator do
  @type robot() :: %{direction: direction(), position: position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ :north, position \\ {0, 0}) do
    cond do
      direction in [:north, :east, :south, :west] ->
        %{direction: direction, position: position}
      true ->
        {:error, "Invalid direction"}
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    Enum.reduce(instructions, robot, fn instruction, robot ->
      case instruction do
        "R" -> %{robot | direction: turn_right(robot.direction)}
        "L" -> %{robot | direction: turn_left(robot.direction)}
        "A" -> advance(robot)
        _ -> {:error, "Invalid instruction"}
      end
    end)
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction(robot) do
    robot.direction
  end

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position(robot) do
    robot.position
  end

  defp turn_right(:north), do: :east
  defp turn_right(:east), do: :south
  defp turn_right(:south), do: :west
  defp turn_right(:west), do: :north

  defp turn_left(:north), do: :west
  defp turn_left(:west), do: :south
  defp turn_left(:south), do: :east
  defp turn_left(:east), do: :north

  defp advance(%{direction: :north, position: {x, y}}), do: %{direction: :north, position: {x, y + 1}}
  defp advance(%{direction: :east, position: {x, y}}), do: %{direction: :east, position: {x + 1, y}}
  defp advance(%{direction: :south, position: {x, y}}), do: %{direction: :south, position: {x, y - 1}}
  defp advance(%{direction: :west, position: {x, y}}), do: %{direction: :west, position: {x - 1, y}}
end