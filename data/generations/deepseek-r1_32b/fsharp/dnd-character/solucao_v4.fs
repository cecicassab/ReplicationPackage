module DndCharacter

open System

static let mutable rng = new Random()

let modifier x =
    ((x - 10) / 2.0) |> floor |> int

let ability() = 
    let rolls = [for _ in 1..4 do rng.Next(1,7)]
    let sorted = rolls |> List.sort
    let topThree = sorted |> List.skip 1
    topThree |> List.sum

type Character = {
    Strength : int
    Dexterity : int
    Constitution : int
    Intelligence : int
    Wisdom : int
    Charisma : int
    HitPoints : int
}

let createCharacter() =
    let strength = ability()
    let dexterity = ability()
    let constitution = ability()
    let intelligence = ability()
    let wisdom = ability()
    let charisma = ability()
    let conMod = modifier constitution
    let hitPoints = 10 + conMod
    { Strength = strength; Dexterity = dexterity; Constitution = constitution; Intelligence = intelligence; Wisdom = wisdom; Charisma = charisma; HitPoints = hitPoints }