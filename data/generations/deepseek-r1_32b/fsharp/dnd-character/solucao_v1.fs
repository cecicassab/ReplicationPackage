module DndCharacter

open System

let modifier x =
    int (Math.Floor ( (float (x - 10)) / 2.0 ))

let ability() =
    let rng = new Random()
    let rolls = [for _ in 1..4 do rng.Next(1,7)]
    let sorted = List.sort rolls
    List.sum (List.skip 1 sorted)

type Character = {
    Strength : int
    Dexterity : int
    Constitution : int
    Intelligence : int
    Wisdom : int
    Charisma : int
    Hitpoints : int
}

let createCharacter() =
    let strength = ability()
    let dexterity = ability()
    let constitution = ability()
    let intelligence = ability()
    let wisdom = ability()
    let charisma = ability()
    let conMod = modifier constitution
    let hitpoints = 10 + conMod
    { Strength = strength; Dexterity = dexterity; Constitution = constitution; Intelligence = intelligence; Wisdom = wisdom; Charisma = charisma; Hitpoints = hitpoints }