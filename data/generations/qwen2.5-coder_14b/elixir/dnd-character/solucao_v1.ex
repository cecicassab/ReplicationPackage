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
    4
    |> :lists.duplicate()
    |> Enum.map(&Enum.random(1..6)/1)
    |> Enum.sort()
    |> Enum.drop(1)
    |> Enum.sum()
  end

  @spec character :: t()
  def character do
    abilities = [:strength, :dexterity, :constitution, :intelligence, :wisdom, :charisma]
    ability_scores = Enum.map(abilities, fn _ -> ability() end)
    constitution = Enum.at(ability_scores, 2)
    hitpoints = 10 + modifier(constitution)

    abilities
    |> Enum.zip(ability_scores)
    |> Enum.into(%{hitpoints: hitpoints})
    |> struct()
  end
end