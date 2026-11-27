module ResistorColorTrio

let label colors =
    let colorMap = 
        Map.ofList [
            "black", 0
            "brown", 1
            "red", 2
            "orange", 3
            "yellow", 4
            "green", 5
            "blue", 6
            "violet", 7
            "grey", 8
            "white", 9
        ]
    
    let firstDigit = colorMap.[colors.[0]]
    let secondDigit = colorMap.[colors.[1]]
    let multiplier = colorMap.[colors.[2]]
    
    let resistanceValue = (firstDigit * 10 + secondDigit) * pown 10 multiplier
    
    if resistanceValue >= 1000 then
        sprintf "%.0f kiloohms" (float resistanceValue / 1000.0)
    else
        sprintf "%d ohms" resistanceValue