module DndCharacter

open System

let modifier x =
    (x - 10) / 2

let ability() = 
    let rollDice() = List.sort [for _ in 1 .. 4 -> Random().Next(1, 7)]
    rollDice() |> List.tail |> List.sum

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
    let constitutionModifier = modifier abilities.[2]
    let hitpoints = 10 + constitutionModifier
    {
        Strength = abilities.[0]
        Dexterity = abilities.[1]
        Constitution = abilities.[2]
        Intelligence = abilities.[3]
        Wisdom = abilities.[4]
        Charisma = abilities.[5]
        Hitpoints = hitpoints
    }