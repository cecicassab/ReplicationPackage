module Diamond

let make letter =
    let rec makeLine lineNum =
        let numDashes = abs (6 - lineNum)
        let numSpaces = 12 - numDashes
        let firstChar = 65 + lineNum
        let lastChar = 65 + (11 - lineNum)
        let firstCharLine = String([| char firstChar |])
        let lastCharLine = String([| char lastChar |])
        let dashLine = String.replicate numDashes "-"
        let spaceLine = String.replicate numSpaces " "
        let line = firstCharLine + dashLine + lastCharLine + spaceLine
        if lineNum = 6 then line
        else line + "\n" + makeLine (phanum + 1)
    makeLine 0