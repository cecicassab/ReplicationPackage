defmodule RobotSimulator do
  defstruct direction: nil, position: nil

  @type robot() :: %Robot{}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    if direction not in [:north, :east, :south, :west] or position == nil or not is_tuple(position) or tuple_size(position) != 2 or not is_integer(elem(position, 0)) or not is_integer(elem(position, 1)) do
      {:error, "Invalid direction or position"}
    else
      %Robot{direction: direction, position: position}
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L" (turn left), and "A" (advance)
  """
  @spec simulate(robot, String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    unless String.chars(instructions) |> Enum.all?(fn c -> c in ['R', 'L', 'A'] end) do
      return {:error, "Invalid instruction"}
    end

    Enum.reduce(String.chars(instructions), robot, fn c, acc ->
      case c do
        'R' ->
          new_dir = right_turn(acc.direction)
          %Robot{acc | direction: new_dir}
        'L' ->
          new_dir = left_turn(acc.direction)
          %Robot{acc | direction: new_dir}
        'A' ->
          dx, dy = direction_delta(acc.direction)
          x = elem(acc.position, 0) + dx
          y = elem(acc.position, 1) + dy
          new_pos = {x, y}
          %Robot{acc | position: new_pos}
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

  # Private helper functions
  defp right_turn(current_dir) do
    case current_dir do
      :north -> :east
      :east -> :south
      :south -> :west
      :west -> :north
    end
  end

  defp left_turn(current_dir) do
    case current_dir do
      :north -> :west
      :east -> :north
      :south -> :east
      :west -> :south
    end
  end

  defp direction_delta(current_dir) do
    case current_dir do
      :north -> {0, 1}
      :east -> {1, 0}
      :south -> {0, -1}
      :west -> {-1, 0}
    end
  end
end