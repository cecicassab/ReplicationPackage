module Diamond

let make letter =
    let alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let index = alphabet.IndexOf(letter)
    let rows = 
        [ for i in 0 .. index do
              let spaces = String.replicate (index - i) " "
              let char = alphabet.[i]
              yield spaces + char + spaces
          for i in index - 1 .. -1 .. 0 do
              let spaces = String.replicate (index - i) " "
              let char = alphabet.[i]
              yield spaces + char + spaces ]
    String.concat "\n" rows