module DndCharacter

open System

let modifier x =
    (x - 10) / 2

let ability() = 
    let rolls = Array.init 4 (fun _ -> Random().Next(1, 7))
    rolls |> Array.sortDescending |> Array.take 3 |> Array.sum

type Character = {
    Strength: int
    Dexterity: int
    Constitution: int
    Intelligence: int
    Wisdom: int
    Charisma: int
    Hitpoints: int
}

let createCharacter() =
    let strength = ability()
    let dexterity = ability()
    let constitution = ability()
    let intelligence = ability()
    let wisdom = ability()
    let charisma = ability()
    let hitpoints = 10 + modifier constitution
    { Strength = strength; Dexterity = dexterity; Constitution = constitution; Intelligence = intelligence; Wisdom = wisdom; Charisma = charisma; Hitpoints = hitpoints }