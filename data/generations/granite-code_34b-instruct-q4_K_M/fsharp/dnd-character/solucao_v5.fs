module DndCharacter

open System

let modifier x =
    (x - 10) / 2 |> int

let ability() = 
    let rnd = Random()
    let dice() = rnd.Next(1, 7)
    [1..4] |> List.map (fun _ -> dice()) |> List.maxBy (fun x -> x) |> List.sumBy (fun x -> x)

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
    let abilities = [1..6] |> List.map (fun _ -> ability())
    let constitution = abilities.[2]
    {
        Strength = abilities.[0]
        Dexterity = abilities.[1]
        Constitution = constitution
        Intelligence = abilities.[3]
        Wisdom = abilities.[4]
        Charisma = abilities.[5]
        HitPoints = 10 + modifier constitution
    }