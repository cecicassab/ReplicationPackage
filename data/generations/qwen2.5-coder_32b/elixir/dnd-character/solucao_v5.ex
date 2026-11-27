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
    1..4
    |> Enum.map(&Enum.random(1..6))
    |> Enum.sort(&>=/2)
    |> Enum.drop(1)
    |> Enum.sum()
  end

  @spec character :: t()
  def character do
    %DndCharacter{
      strength: ability(),
      dexterity: ability(),
      constitution: ability(),
      intelligence: ability(),
      wisdom: ability(),
      charisma: ability()
    }
    |> calculate_hitpoints()
  end

  defp calculate_hitpoints(character) do
    hitpoints = 10 + modifier(character.constitution)
    %DndCharacter{character | hitpoints: hitpoints}
  end
end