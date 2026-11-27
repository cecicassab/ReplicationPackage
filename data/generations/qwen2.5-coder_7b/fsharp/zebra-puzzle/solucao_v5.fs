module ZebraPuzzle

open System.Collections.Generic

let solveZebraPuzzle () =
    let rec solve houses =
        match houses with
        | [e; s; m; n; j] ->
            if e.Color = "Red" && e.Nationality = "Englishman" &&
               s.Pet = "Dog" && s.Color = "Ivory" && s.Nationality = "Spaniard" &&
               m.Color = "Green" && m.Beverage = "Coffee" &&
               n.Nationality = "Ukrainian" && n.Beverage = "Tea" &&
               m.Color = "Ivory" && m.Color = "Green" &&
               s.Hobby = "Dancing" && s.Color = "Yellow" && s.Occupation = "Painter" &&
               m.Beverage = "Milk" && m.Position = 3 &&
               n.Position = 1 && n.Hobby = "Reading" && n.Position = 2 &&
               n.Position = 3 && n.Hobby = "Football" && n.Beverage = "Orange Juice" &&
               j.Nationality = "Japanese" && j.Occupation = "Chess" &&
               n.Position = 2 && n.Hobby = "Reading" && n.Position = 3 &&
               n.Hobby = "Reading" && n.Position = 4 && n.Hobby = "Reading" && n.Position = 5
            then
                (e.Name, m.Beverage, s.Name)
            else
                solve (List.tail houses)
        | _ -> failwith "No solution found"

    let houses =
        [ { Name = "Englishman"; Nationality = "Englishman"; Color = "Red"; Pet = "None"; Beverage = "None"; Hobby = "None"; Occupation = "None"; Position = 1 }
          { Name = "Spaniard"; Nationality = "Spaniard"; Color = "Ivory"; Pet = "Dog"; Beverage = "None"; Hobby = "Dancing"; Occupation = "None"; Position = 2 }
          { Name = "Ukrainian"; Nationality = "Ukrainian"; Color = "None"; Pet = "None"; Beverage = "Tea"; Hobby = "None"; Occupation = "None"; Position = 3 }
          { Name = "Norwegian"; Nationality = "Norwegian"; Color = "None"; Pet = "None"; Beverage = "None"; Hobby = "Reading"; Occupation = "None"; Position = 4 }
          { Name = "Japanese"; Nationality = "Japanese"; Color = "None"; Pet = "None"; Beverage = "None"; Hobby = "Football"; Occupation = "Chess"; Position = 5 } ]

    solve houses