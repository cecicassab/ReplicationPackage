defmodule RobotSimulator do
  @type robot() :: {direction(), position()}
  @type direction() :: :north | :east | :south | :west
  @type position() :: {integer(), integer()}

  @doc """
  Create a Robot Simulator given an initial direction and position.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec create(direction, position) :: robot() | {:error, String.t()}
  def create(direction, position) when direction in [:north, :east, :south, :west] and is_tuple(position) and tuple_size(position) == 2 do
    {:ok, {direction, position}}
  end
  def create(_, _), do: {:error, "Invalid direction or position"}

  @doc """
  Simulate the robot's movement given a string of instructions.

  Valid instructions are: "R" (turn right), "L", (turn left), and "A" (advance)
  """
  @spec simulate(robot, instructions :: String.t()) :: robot() | {:error, String.t()}
  def simulate({direction, position} = robot, instructions) when is_binary(instructions) do
    instructions
    |> String.graphemes()
    |> Enum.reduce(robot, fn instruction, {direction, position} ->
      case instruction do
        "R" -> {turn_right(direction), position}
        "L" -> {turn_left(direction), position}
        "A" -> {direction, advance(direction, position)}
        _ -> {:error, "Invalid instruction"}
      end
    end)
  end

  @doc """
  Return the robot's direction.

  Valid directions are: `:north`, `:east`, `:south`, `:west`
  """
  @spec direction(robot) :: direction()
  def direction({direction, _position}), do: direction

  @doc """
  Return the robot's position.
  """
  @spec position(robot) :: position()
  def position({_direction, position}), do: position

  defp turn_right(direction) do
    case direction do
      :north -> :east
      :east -> :south
      :south -> :west
      :west -> :north
    end
  end

  defp turn_left(direction) do
    case direction do
      :north -> :west
      :east -> :north
      :south -> :east
      :west -> :south
    end
  end

  defp advance(:north, {x, y}), do: {x, y + 1}
  defp advance(:east, {x, y}), do: {x + 1, y}
  defp advance(:south, {x, y}), do: {x, y - 1}
  defp advance(:west, {x, y}), do: {x - 1, y}
end