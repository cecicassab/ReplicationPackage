module DndCharacter

open System
open System.Linq

let modifier x =
    (x - 10) / 2

let ability() =
    let dice = Seq.replicate 4 (Random().Next(1, 7))
    dice |> Seq.sortDescending |> Seq.skip 1 |> Seq.sum

// Define the Character type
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
    let abilities = [for _ in 1 .. 6 -> ability()]
    let hitpoints = 10 + modifier abilities.[2]
    {
        Strength = abilities.[0]
        Dexterity = abilities.[1]
        Constitution = abilities.[2]
        Intelligence = abilities.[3]
        Wisdom = abilities.[4]
        Charisma = abilities.[5]
        Hitpoints = hitpoints
    }