module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDayOfMonth = DateTime(year, month, 1)
    let dayOfWeekInt = int (Enum.Parse(typeof<DayOfWeek>, dayOfWeek.ToString()))
    let daysToFirstDayOfWeek = (dayOfWeekInt - int firstDayOfMonth.DayOfWeek) % 7

    let mutable date = firstDayOfMonth.AddDays(float daysToFirstDayOfWeek)

    match week with
    | First -> date
    | Second -> date.AddDays(7.0)
    | Third -> date.AddDays(14.0)
    | Fourth -> date.AddDays(21.0)
    | Last ->
        let lastDayOfMonth = DateTime(year, month + 1, 1).AddDays(-1.0)
        let daysToLastDayOfWeek = (int lastDayOfMonth.DayOfWeek - dayOfWeekInt + 7) % 7
        lastDayOfMonth.AddDays(float (-daysToLastDayOfWeek))
    | Teenth ->
        let mutable teenthDate = date
        while teenthDate.Day < 13 do
            teenthDate <- teenthDate.AddDays(1.0)
        teenthDate