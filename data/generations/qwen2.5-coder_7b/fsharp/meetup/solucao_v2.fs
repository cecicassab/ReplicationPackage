module Meetup

open System
open System.Globalization

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let startDate = new DateTime(year, month, 1)
    let firstDayOfWeek = startDate.DayOfWeek
    let offset = int dayOfWeek - int firstDayOfWeek
    let firstDayOfMonthIsTargetDay = offset >= 0 && offset < 7

    let getDayOfWeek day =
        if day.DayOfWeek = dayOfWeek then day else getDayOfWeek day.AddDays(1)

    let getTeenthDayOfMonth =
        seq { 13 .. 19 }
        |> Seq.map (fun d -> new DateTime(year, month, d))
        |> Seq.find (fun d -> d.DayOfWeek = dayOfWeek)

    let getWeekdayOnNth day n =
        seq { 1 .. daysInMonth }
        |> Seq.map (fun d -> new DateTime(year, month, d))
        |> Seq.filter (fun d -> d.DayOfWeek = dayOfWeek)
        |> Seq.item (n - 1)

    match week with
    | First -> if firstDayOfMonthIsTargetDay then startDate else getDayOfWeek startDate.AddDays(offset)
    | Second -> getDayOfWeek startDate.AddDays(offset + 7)
    | Third -> getDayOfWeek startDate.AddDays(offset + 14)
    | Fourth -> getDayOfWeek startDate.AddDays(offset + 21)
    | Last -> getDayOfWeek (new DateTime(year, month, daysInMonth)).AddDays(-(int dayOfWeek - int (new DateTime(year, month, daysInMonth)).DayOfWeek))
    | Teenth -> getTeenthDayOfMonth