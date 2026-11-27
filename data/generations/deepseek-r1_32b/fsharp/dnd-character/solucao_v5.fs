module DndCharacter

open System

let rng = new Random()

let modifier x =
    if (x - 10) % 2 = 0 then (x - 10) / 2
    else (x - 10 - 1) / 2

let ability() = 
    let dice = [for _ in 1..4 do rng.Next(1,7)]
    let sorted = List.sort dice
    let topThree = List.skip 1 sorted
    List.sum topThree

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