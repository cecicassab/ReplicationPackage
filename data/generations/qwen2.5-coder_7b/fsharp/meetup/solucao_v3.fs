module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let startDate = DateTime(year, month, 1)
    let firstDayOfWeek = startDate.DayOfWeek
    let daysOffset = int dayOfWeek - int firstDayOfWeek
    let firstDayOfMonth = if daysOffset >= 0 then daysOffset else daysOffset + 7
    let teenthDay = if week = Teenth then 13 else firstDayOfMonth + (int week - 1) * 7
    let targetDay = if teenthDay > daysInMonth then teenthDay - 7 else teenthDay
    DateTime(year, month, targetDay)