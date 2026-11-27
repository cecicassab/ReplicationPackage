module DndCharacter

open System

let modifier (x: int) =
    (x - 10) / 2

let ability() =
    let rollDice () = [ for _ in 1 .. 4 -> (System.Random().Next(1, 7)) ]
    let sortedRolls = rollDice () |> List.sortDescending
    sortedRolls.[0] + sortedRolls.[1] + sortedRolls.[2]

type Character =
    { Strength: int
      Dexterity: int
      Constitution: int
      Intelligence: int
      Wisdom: int
      Charisma: int
      Hitpoints: int }

let createCharacter() =
    let strength = ability()
    let dexterity = ability()
    let constitution = ability()
    let intelligence = ability()
    let wisdom = ability()
    let charisma = ability()
    let hitpoints = 10 + modifier constitution
    { Strength = strength
      Dexterity = dexterity
      Constitution = constitution
      Intelligence = intelligence
      Wisdom = wisdom
      Charisma = charisma
      Hitpoints = hitpoints }