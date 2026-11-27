module DndCharacter

open System

let modifier x =
    (x - 11) / 2

let ability() =
    let rolls = [for _ in 1..4 do yield (new Random().Next(1,7))]
    let sum = List.sum rolls
    let min = List.min rolls
    sum - min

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