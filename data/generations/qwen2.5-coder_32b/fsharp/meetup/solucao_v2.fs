module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let dates = [1..daysInMonth]
    let isCorrectDay date = (DateTime(year, month, date).DayOfWeek = dayOfWeek)
    let teenthDates = [13..19]
    let correctDates = dates |> List.filter isCorrectDay
    let nthDate n = correctDates.[n - 1]
    let lastDate = correctDates |> List.last
    let teenthDate = teenthDates |> List.filter isCorrectDay |> List.head
    match week with
    | First -> DateTime(year, month, nthDate 1)
    | Second -> DateTime(year, month, nthDate 2)
    | Third -> DateTime(year, month, nthDate 3)
    | Fourth -> DateTime(year, month, nthDate 4)
    | Last -> DateTime(year, month, lastDate)
    | Teenth -> DateTime(year, month, teenthDate)