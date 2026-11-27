module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let dates = [1..daysInMonth]
    let isCorrectDay date = (DateTime(year, month, date).DayOfWeek = dayOfWeek)
    let teenthDates = [13..19]
    
    let datesMatchingDay =
        match week with
        | First -> dates |> List.filter isCorrectDay |> List.tryHead
        | Second -> dates |> List.filter isCorrectDay |> List.tryItem 1
        | Third -> dates |> List.filter isCorrectDay |> List.tryItem 2
        | Fourth -> dates |> List.filter isCorrectDay |> List.tryItem 3
        | Last -> dates |> List.filter isCorrectDay |> List.rev |> List.tryHead
        | Teenth -> teenthDates |> List.filter isCorrectDay |> List.tryHead
    
    match datesMatchingDay with
    | Some day -> DateTime(year, month, day)
    | None -> failwith "No matching date found"