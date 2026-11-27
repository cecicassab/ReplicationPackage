module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let dates = [1 .. daysInMonth]
    let isCorrectDay date = (DateTime(year, month, date).DayOfWeek = dayOfWeek)
    let teenthDates = [13 .. 19]
    
    let correctDates =
        match week with
        | First -> dates |> List.filter isCorrectDay |> List.take 1
        | Second -> dates |> List.filter isCorrectDay |> List.skip 1 |> List.take 1
        | Third -> dates |> List.filter isCorrectDay |> List.skip 2 |> List.take 1
        | Fourth -> dates |> List.filter isCorrectDay |> List.skip 3 |> List.take 1
        | Last -> dates |> List.filter isCorrectDay |> List.rev |> List.take 1
        | Teenth -> teenthDates |> List.filter isCorrectDay
    
    match correctDates with
    | [date] -> DateTime(year, month, date)
    | _ -> failwith "No valid date found"