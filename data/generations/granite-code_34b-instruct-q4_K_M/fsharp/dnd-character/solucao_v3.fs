module DndCharacter

open System

let modifier x =
    x - 10 |> int >> (/) 2 |> int

let ability() = 
    let rnd = Random()
    [1..4]
    |> List.map (fun _ -> rnd.Next(1, 7))
    |> List.sort
    |> List.skip 1
    |> List.sum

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
    {
        Strength = ability()
        Dexterity = ability()
        Constitution = ability()
        Intelligence = ability()
        Wisdom = ability()
        Charisma = ability()
        HitPoints = 10 + modifier (ability())
    }