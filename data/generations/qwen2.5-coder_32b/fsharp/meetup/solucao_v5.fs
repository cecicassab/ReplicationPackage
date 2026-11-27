module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let dates = [1 .. daysInMonth]
    let isCorrectDay date = (DateTime(year, month, date).DayOfWeek = dayOfWeek)
    let correctDays = dates |> List.filter isCorrectDay

    match week with
    | First -> correctDays.[0]
    | Second -> correctDays.[1]
    | Third -> correctDays.[2]
    | Fourth -> correctDays.[3]
    | Last -> correctDays.[List.length correctDays - 1]
    | Teenth -> correctDays |> List.find (fun d -> d >= 13 && d <= 19)
    |> DateTime(year, month)