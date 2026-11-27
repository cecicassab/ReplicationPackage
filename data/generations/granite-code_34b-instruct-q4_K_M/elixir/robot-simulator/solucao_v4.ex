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
  def simulate({ direction, position }, instructions) do
    { new_direction, new_position } = Enum.reduce(String.graphemes(instructions), { direction, position }, fn
      "R", { :north, position } -> { :east, position }
      "R", { :east, position } -> { :south, position }
      "R", { :south, position } -> { :west, position }
      "R", { :west, position } -> { :north, position }
      "L", { :north, position } -> { :west, position }
      "L", { :west, position } -> { :south, position }
      "L", { :south, position } -> { :east, position }
      "L", { :east, position } -> { :north, position }
      "A", { direction, { x, y } } -> { direction, { x, y + 1 } }
      _, acc -> acc
    end)
    { new_direction, new_position }
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction({ direction, _position }) do
    direction
  end

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position({ _direction, position }) do
    position
  end
end