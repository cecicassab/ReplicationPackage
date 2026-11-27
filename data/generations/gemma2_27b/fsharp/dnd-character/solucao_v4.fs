module DndCharacter

open System

let modifier x =
    (x - 10) / 2

let ability() = 
    let rolls = [| for _ in 1..4 -> System.Random().Next(1, 7) |]
    rolls |> Array.sort |> Array.rev |> Array.take 3 |> Array.sum

// TODO: define the Character type
type Character = {
    Strength: int
    Dexterity: int
    Constitution: int
    Intelligence: int
    Wisdom: int
    Charisma: int
    HitPoints: int
}

let createCharacter() =
    let strength = ability()
    let dexterity = ability()
    let constitution = ability()
    let intelligence = ability()
    let wisdom = ability()
    let charisma = ability()
    let hitPoints = 10 + modifier constitution
    { Strength = strength
      Dexterity = dexterity
      Constitution = constitution
      Intelligence = intelligence
      Wisdom = wisdom
      Charisma = charisma
      HitPoints = hitPoints }