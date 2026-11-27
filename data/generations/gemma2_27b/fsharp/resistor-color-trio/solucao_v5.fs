module ResistorColorTrio

let label colors =
    let colorValues = 
        [| "black"; "brown"; "red"; "orange"; "yellow"; "green"; "blue"; "violet"; "grey"; "white" |]
    let firstDigit = Array.findIndex (fun c -> c = colors.[0]) colorValues
    let secondDigit = Array.findIndex (fun c -> c = colors.[1]) colorValues
    let mainValue = firstDigit * 10 + secondDigit
    let multiplier = Array.findIndex (fun c -> c = colors.[2]) colorValues
    let resistance = mainValue * (int (System.Math.Pow(10.0, float multiplier)))

    if resistance >= 1000 then
        sprintf "%d kiloohms" (resistance / 1000)
    else
        sprintf "%d ohms" resistance