defmodule RobotSimulator do
  @type robot() :: %Robot{direction: direction(), position: position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  defstruct direction: nil, position: nil

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction \\ nil, position \\ nil) do
    if direction not in [:north, :east, :south, :west] or direction == nil do
      {:error, "Invalid direction"}
    else
      if position == nil or not is_tuple(position) or tuple_size(position) != 2 do
        {:error, "Invalid position"}
      else
        x = elem(position, 0)
        y = elem(position, 1)
        if is_integer(x) and is_integer(y) do
          %Robot{direction: direction, position: position}
        else
          {:error, "Invalid position"}
        end
      end
    end
  end

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, String.t()) :: robot() | {:error, String.t()}
  def simulate(robot, instructions) do
    # Check all instructions are valid
    valid = Enum.all?(instructions, fn c -> c in ['R', 'L', 'A'] end)
    if not valid do
      {:error, "Invalid instruction"}
    else
      # Process each instruction
      Enum.reduce(instructions, robot, fn char, acc ->
        case char do
          'R' ->
            current_dir = direction(acc)
            new_dir = right_turn()[current_dir]
            %Robot{acc | direction: new_dir}
          'L' ->
            current_dir = direction(acc)
            new_dir = left_turn()[current_dir]
            %Robot{acc | direction: new_dir}
          'A' ->
            current_dir = direction(acc)
            {dx, dy} = deltas()[current_dir]
            {x, y} = position(acc)
            new_x = x + dx
            new_y = y + dy
            %Robot{acc | position: {new_x, new_y}}
        end
      end)
    end
  end

  defp right_turn do
    %{
      north: :east,
      east: :south,
      south: :west,
      west: :north
    }
  end

  defp left_turn do
    %{
      north: :west,
      west: :south,
      south: :east,
      east: :north
    }
  end

  defp deltas do
    %{
      north: {0, 1},
      east: {1, 0},
      south: {0, -1},
      west: {-1, 0}
    }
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
end