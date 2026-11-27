defmodule RobotSimulator do
  @type robot() :: %{direction: direction(), position: position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @directions [:north, :east, :south, :west]

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ :north, position \\ {0, 0}) do
    if direction in @directions and is_tuple(position) and tuple_size(position) == 2 and is_integer(elem(position, 0)) and is_integer(elem(position, 1)) do
      %{direction: direction, position: position}
    else
      {:error, "invalid position or direction"}
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    instructions
    |> String.graphemes()
    |> Enum.reduce_while(robot, fn
      "R", robot -> {:cont, turn(robot, :right)}
      "L", robot -> {:cont, turn(robot, :left)}
      "A", robot -> {:cont, advance(robot)}
      _, _ -> {:halt, {:error, "invalid instruction"}}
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

  defp turn(robot, :right) do
    index = Enum.find_index(@directions, &(&1 == robot.direction))
    %{robot | direction: Enum.at(@directions, rem(index + 1, 4))}
  end

  defp turn(robot, :left) do
    index = Enum.find_index(@directions, &(&1 == robot.direction))
    %{robot | direction: Enum.at(@directions, rem(index - 1, 4))}
  end

  defp advance(robot) do
    {x, y} = robot.position
    new_position = case robot.direction do
      :north -> {x, y + 1}
      :east -> {x + 1, y}
      :south -> {x, y - 1}
      :west -> {x - 1, y}
    end
    %{robot | position: new_position}
  end
end