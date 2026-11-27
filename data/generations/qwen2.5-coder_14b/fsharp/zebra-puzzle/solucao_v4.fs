module ZebraPuzzle

type House = {
    Color: string
    Nationality: string
    Pet: string
    Beverage: string
    Hobby: string
}

let houses = Array.create 5 { Color = ""; Nationality = ""; Pet = ""; Beverage = ""; Hobby = "" }

let rec solve constraints houses =
    match constraints with
    | [] -> houses
    | constraint_ :: rest ->
        let validHouses = houses |> Array.filter constraint_
        if validHouses.Length = 0 then failwith "No solution"
        let newHouses = houses |> Array.map (fun house -> if Array.contains house validHouses then { house with Nationality = "Solved" } else house)
        solve rest newHouses

let isRed house = house.Color = "red"
let isEnglishman house = house.Nationality = "Englishman"
let ownsDog house = house.Pet = "dog"
let drinksCoffee house = house.Beverage = "coffee"
let drinksTea house = house.Beverage = "tea"
let isGreen house = house.Color = "green"
let isIvory house = house.Color = "ivory"
let likesDancing house = house.Hobby = "dancing"
let isPainter house = house.Hobby = "painter"
let drinksMilk house = house.Beverage = "milk"
let isNorwegian house = house.Nationality = "Norwegian"
let enjoysReading house = house.Hobby = "reading"
let ownsFox house = house.Pet = "fox"
let ownsHorse house = house.Pet = "horse"
let drinksOrangeJuice house = house.Beverage = "orange juice"
let isJapanese house = house.Nationality = "Japanese"
let playsChess house = house.Hobby = "chess"
let isBlue house = house.Color = "blue"

let constraints = [
    (fun house -> isRed house && isEnglishman house)
    (fun house -> ownsDog house && house.Nationality = "Spaniard")
    (fun house -> drinksCoffee house && isGreen house)
    (fun house -> drinksTea house && house.Nationality = "Ukrainian")
    (fun house -> isGreen house && isIvory house && Array.exists (fun h -> isIvory h && h.Index = house.Index - 1) houses)
    (fun house -> likesDancing house && ownsSnail house)
    (fun house -> isPainter house && house.Color = "yellow")
    (fun house -> drinksMilk house && house.Index = 2)
    (fun house -> isNorwegian house && house.Index = 0)
    (fun house -> enjoysReading house && Array.exists (fun h -> ownsFox h && abs (h.Index - house.Index) = 1) houses)
    (fun house -> isPainter house && Array.exists (fun h -> ownsHorse h && abs (h.Index - house.Index) = 1) houses)
    (fun house -> drinksOrangeJuice house && house.Hobby = "football")
    (fun house -> isJapanese house && playsChess house)
    (fun house -> isNorwegian house && Array.exists (fun h -> isBlue h && abs (h.Index - house.Index) = 1) houses)
]

let solution = solve constraints houses

let whoDrinksWater = solution |> Array.find (fun house -> house.Beverage = "water") |> (fun house -> house.Nationality)
let whoOwnsZebra = solution |> Array.find (fun house -> house.Pet = "zebra") |> (fun house -> house.Nationality)

whoDrinksWater, whoOwnsZebra