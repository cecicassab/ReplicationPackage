module DndCharacter

open System
open System.Linq

let modifier x =
    (x - 10) / 2

let ability() =
    let dice = Seq.replicate 4 (Random().Next(1, 7))
    dice |> Seq.sortDescending |> Seq.skip 1 |> Seq.sum

// TODO: define the Character type

let createCharacter() =
    let abilities = Seq.replicate 6 ability
    let constitution = abilities.[2]
    let hitpoints = 10 + modifier constitution
    { Strength = abilities.[0]
      Dexterity = abilities.[1]
      Constitution = constitution
      Intelligence = abilities.[3]
      Wisdom = abilities.[4]
      Charisma = abilities.[5]
      Hitpoints = hitpoints }