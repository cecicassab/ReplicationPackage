module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek =
    let firstDay = DateTime(year, month, 1)
    let firstDayOfWeek = firstDay.DayOfWeek
    let offset =
        match (week, dayOfWeek) with
        | (Teenth, d) ->
            let target = DateTime(year, month, 13)
            if target.DayOfWeek = d then 0 else 7
        | (First, d) ->
            let daysFromFirst = int d - int firstDayOfWeek
            if daysFromFirst < 0 then 7 + daysFromFirst else daysFromFirst
        | (Second, d) ->
            let daysFromFirst = int d - int firstDayOfWeek
            if daysFromFirst < 0 then 7 + daysFromFirst else daysFromFirst + 7
        | (Third, d) ->
            let daysFromFirst = int d - int firstDayOfWeek
            if daysFromFirst < 0 then 7 + daysFromFirst else daysFromFirst + 14
        | (Fourth, d) ->
            let daysFromFirst = int d - int firstDayOfWeek
            if daysFromFirst < 0 then 7 + daysFromFirst else daysFromFirst + 21
        | (Last, d) ->
            let daysInMonth = DateTime.DaysInMonth(year, month)
            let target = DateTime(year, month, daysInMonth)
            let daysFromLast = int d - int target.DayOfWeek
            if daysFromLast < 0 then 7 + daysFromLast else daysFromLast
        | _ -> failwith "Invalid input"
    firstDay.AddDays(float offset)