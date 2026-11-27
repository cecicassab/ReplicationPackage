defmodule RobotSimulator do
  defstruct [:direction, :position]

  @type robot() :: %Robot{direction: direction(), position: position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    if direction not in [:north, :east, :south, :west] do
      {:error, "invalid direction"}
    else
      if !is_tuple(position) || tuple_size(position) != 2 ||
         !is_integer(elem(position, 0)) || !is_integer(elem(position, 1)) do
        {:error, "invalid position"}
      else
        %Robot{direction: direction, position: position}
      end
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    Enum.reduce(instructions, robot, fn cmd, acc ->
      if is_tuple(acc) and elem(acc, 0) == :error do
        acc
      else
        case cmd do
          'R' ->
            current_dir = acc.direction
            new_dir = right_turn(current_dir)
            %Robot{acc | direction: new_dir}
          'L' ->
            current_dir = acc.direction
            new_dir = left_turn(current_dir)
            %Robot{acc | direction: new_dir}
          'A' ->
            current_dir = acc.direction
            {x, y} = acc.position
            new_pos = case current_dir do
              :north -> {x, y + 1}
              :east -> {x + 1, y}
              :south -> {x, y - 1}
              :west -> {x - 1, y}
            end
            %Robot{acc | position: new_pos}
          _ ->
            {:error, "invalid instruction"}
        end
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

  defp right_turn(dir) do
    case dir do
      :north -> :east
      :east -> :south
      :south -> :west
      :west -> :north
    end
  end

  defp left_turn(dir) do
    case dir do
      :north -> :west
      :east -> :north
      :south -> :east
      :west -> :south
    end
  end
end