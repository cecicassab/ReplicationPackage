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
    (score - 10) |> div(2)
  end

  @spec ability :: pos_integer()
  def ability do
    dice = Enum.map(1..4, fn _ -> 
      :random.uniform(6) |> Float.floor() + 1 
    end)
    sorted = Enum.sort(dice)
    sum = Enum.sum(List.last(sorted, 3))
    sum
  end

  @spec character :: t()
  def character do
    strength = ability()
    dexterity = ability()
    constitution = ability()
    intelligence = ability()
    wisdom = ability()
    charisma = ability()
    con_mod = modifier(constitution)
    hitpoints = 10 + con_mod
    %DndCharacter{
      strength: strength,
      dexterity: dexterity,
      constitution: constitution,
      intelligence: intelligence,
      wisdom: wisdom,
      charisma: charisma,
      hitpoints: hitpoints
    }
  end
end