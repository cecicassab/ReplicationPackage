module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDay = DateTime(year, month, 1)
    let firstDayOfWeek = firstDay.DayOfWeek

    let offset =
        match week with
        | First -> 0
        | Second -> 7
        | Third -> 14
        | Fourth -> 21
        | Last -> (DateTime.DaysInMonth(year, month) - 7)
        | Teenth ->
            let start = 13 - (firstDay.Day % 10)
            if start = 20 then 14 else start

    let target = dayOfWeek - firstDayOfWeek
    let day = offset + int target

    DateTime(year, month, day)