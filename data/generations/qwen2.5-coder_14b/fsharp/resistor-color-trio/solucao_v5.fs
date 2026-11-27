module ResistorColorTrio

let label colors =
    let colorValues = 
        Map.ofList [
            ("black", 0)
            ("brown", 1)
            ("red", 2)
            ("orange", 3)
            ("yellow", 4)
            ("green", 5)
            ("blue", 6)
            ("violet", 7)
            ("grey", 8)
            ("white", 9)
        ]

    let firstDigit = colorValues.[colors.[0]]
    let secondDigit = colorValues.[colors.[1]]
    let multiplier = colorValues.[colors.[2]]

    let value = (firstDigit * 10 + secondDigit) * pown 10 multiplier

    if value >= 1000 then
        sprintf "%d kiloohms" (value / 1000)
    else
        sprintf "%d ohms" value