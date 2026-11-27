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
    rolls = Enum.map(1..4, fn _ -> :random.integer(1, 6) end)
    sorted = Enum.sort(rolls)
    sum = Enum.sum(List.last(sorted, 3))
    sum
  end

  @spec character :: t()
  def character do
    abilities = Enum.map([:strength, :dexterity, :constitution, :intelligence, :wisdom, :charisma], fn _ -> ability() end)
    constitution = abilities[2]
    hitpoints = 10 + modifier(constitution)
    %DndCharacter{
      strength: abilities[0],
      dexterity: abilities[1],
      constitution: constitution,
      intelligence: abilities[3],
      wisdom: abilities[4],
      charisma: abilities[5],
      hitpoints: hitpoints
    }
  end
end