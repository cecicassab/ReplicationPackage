module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDay = DateTime(year, month, 1)
    let targetDay = firstDay.AddDays(float (7 * (week - 1)))
    let rec findTargetDay dayOfWeek targetDay =
        if targetDay.DayOfWeek = dayOfWeek then targetDay
        else findTargetDay dayOfWeek (targetDay.AddDays(7.0))
    findTargetDay dayOfWeek targetDay