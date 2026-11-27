defmodule RobotSimulator do
  defstruct direction: nil, position: {0, 0}

  @type robot() :: %RobotSimulator{}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    if direction == nil or position == nil do
      {:error, "invalid arguments"}
    else
      case direction do
        :north -> :north
        :east -> :east
        :south -> :south
        :west -> :west
        _ -> return {:error, "invalid direction"}
      end
      if not is_tuple(position) or tuple_size(position) != 2 do
        {:error, "invalid position"}
      else
        {x, y} = position
        if not is_integer(x) or not is_integer(y) do
          {:error, "invalid position"}
        else
          %RobotSimulator{direction: direction, position: position}
        end
      end
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    if not is_struct(robot, RobotSimulator) do
      return robot
    end

    Enum.reduce_while(instructions, robot, fn char, acc_robot ->
      case char do
        'R' -> {:cont, turn_right(acc_robot)}
        'L' -> {:cont, turn_left(acc_robot)}
        'A' -> {:cont, advance(acc_robot)}
        _ -> {:halt, {:error, "invalid instruction"}}
      end
    end)
  end

  defp turn_right(robot) do
    current_dir = robot.direction
    new_dir = case current_dir do
      :north -> :east
      :east -> :south
      :south -> :west
      :west -> :north
    end
    %RobotSimulator{robot | direction: new_dir}
  end

  defp turn_left(robot) do
    current_dir = robot.direction
    new_dir = case current_dir do
      :north -> :west
      :west -> :south
      :south -> :east
      :east -> :north
    end
    %RobotSimulator{robot | direction: new_dir}
  end

  defp advance(robot) do
    current_dir = robot.direction
    {x, y} = robot.position
    new_pos = case current_dir do
      :north -> {x, y + 1}
      :east -> {x + 1, y}
      :south -> {x, y - 1}
      :west -> {x - 1, y}
    end
    %RobotSimulator{robot | position: new_pos}
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction(robot) do
    if is_struct(robot, RobotSimulator) do
      robot.direction
    else
      robot
    end
  end

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position(robot) do
    if is_struct(robot, RobotSimulator) do
      robot.position
    else
      robot
    end
  end
end