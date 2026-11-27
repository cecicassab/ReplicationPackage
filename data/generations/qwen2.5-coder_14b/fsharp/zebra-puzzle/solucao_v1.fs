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
    if constraints = [] then
        houses
    else
        let (constraintFunc, restConstraints) = List.head constraints, List.tail constraints
        let validHouses = Array.filter constraintFunc houses
        if validHouses.Length = 0 then
            failwith "No solution"
        else
            let newHouses = Array.map (fun house -> { house with Nationality = "Norwegian" }) houses
            solve restConstraints newHouses

let isNorwegian house = house.Nationality = "Norwegian"
let isEnglishman house = house.Nationality = "Englishman"
let isSpaniard house = house.Nationality = "Spaniard"
let isUkrainian house = house.Nationality = "Ukrainian"
let isJapanese house = house.Nationality = "Japanese"

let isRed house = house.Color = "red"
let isGreen house = house.Color = "green"
let isIvory house = house.Color = "ivory"
let isYellow house = house.Color = "yellow"
let isBlue house = house.Color = "blue"

let drinksCoffee house = house.Beverage = "coffee"
let drinksTea house = house.Beverage = "tea"
let drinksOrangeJuice house = house.Beverage = "orange juice"

let ownsDog house = house.Pet = "dog"
let ownsFox house = house.Pet = "fox"
let ownsHorse house = house.Pet = "horse"
let ownsSnail house = house.Pet = "snail"

let likesDancing house = house.Hobby = "dancing"
let playsChess house = house.Hobby = "chess"
let playsFootball house = house.Hobby = "football"
let isPainter house = house.Hobby = "painter"

let nextTo predicate house =
    let index = Array.findIndex (fun h -> predicate h) houses
    index > 0 && predicate houses.[index - 1] || index < 4 && predicate houses.[index + 1]

let constraints =
    [
        (fun house -> isNorwegian house && isFirstHouse house)
        (fun house -> isEnglishman house && isRed house)
        (fun house -> isSpaniard house && ownsDog house)
        (fun house -> isGreen house && drinksCoffee house)
        (fun house -> isUkrainian house && drinksTea house)
        (fun house -> isGreen house && nextTo isIvory house)
        (fun house -> ownsSnail house && likesDancing house)
        (fun house -> isYellow house && isPainter house)
        (fun house -> isMiddleHouse house && drinksMilk house)
        (fun house -> isNorwegian house && nextTo isBlue house)
        (fun house -> playsFootball house && drinksOrangeJuice house)
        (fun house -> isJapanese house && playsChess house)
        (fun house -> isPainter house && nextTo ownsHorse house)
        (fun house -> ownsFox house && nextTo playsFootball house)
    ]

let solution = solve constraints houses

let whoDrinksWater = Array.find (fun house -> house.Beverage = "water") solution
let whoOwnsZebra = Array.find (fun house -> house.Pet = "zebra") solution

whoDrinksWater.Nationality, whoOwnsZebra.Nationality