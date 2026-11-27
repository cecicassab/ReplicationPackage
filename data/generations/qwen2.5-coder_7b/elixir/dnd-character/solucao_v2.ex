defmodule DndCharacter do
  @type t :: %__MODULE__{
          strength: pos_integer(),
          dexterity: pos_integer(),
          constitution: pos_integer(),
          intelligence: pos_integer(),
          wisdom: pos_integer(),
          charisma: pos_integer(),
          hitpoints: pos_integer()
        }

  defstruct ~w[strength dexterity constitution intelligence wisdom charisma hitpoints]a

  @spec modifier(pos_integer()) :: integer()
  def modifier(score) do
    div(score - 10, 2)
  end

  @spec ability :: pos_integer()
  def ability do
    {d1, d2, d3, d4} = {Enum.random(1..6), Enum.random(1..6), Enum.random(1..6), Enum.random(1..6)}
    Enum.sum(Enum.sort([d1, d2, d3, d4], :desc) |> Enum.slice(0, 3))
  end

  @spec character :: t()
  def character do
    constitution = ability()
    hitpoints = 10 + modifier(constitution)
    %__MODULE__{
      strength: ability(),
      dexterity: ability(),
      constitution: constitution,
      intelligence: ability(),
      wisdom: ability(),
      charisma: ability(),
      hitpoints: hitpoints
    }
  end
end