module Meetup

open System
open System.Globalization

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let startDate = new DateTime(year, month, 1)
    let firstDayOfWeek = startDate.DayOfWeek
    let offset = int dayOfWeek - int firstDayOfWeek
    let firstDayOfMonth = if offset >= 0 then offset else offset + 7
    let teenthDays = seq { 13 .. 19 } |> Seq.filter (fun d -> new DateTime(year, month, d).DayOfWeek = dayOfWeek)
    let findWeek dayOfWeek week =
        match week with
        | First -> startDate.AddDays(firstDayOfMonth)
        | Second -> startDate.AddDays(firstDayOfMonth + 7)
        | Third -> startDate.AddDays(firstDayOfMonth + 14)
        | Fourth -> startDate.AddDays(firstDayOfMonth + 21)
        | Last -> startDate.AddDays(daysInMonth - int (startDate.DayOfWeek) - 6)
        | Teenth -> teenthDays |> Seq.head
    findWeek dayOfWeek week