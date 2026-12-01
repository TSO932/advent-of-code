namespace _2026

open System

module Day01Part2 =

    let run (input: seq<string>) =

        input
        |> Seq.countBy id
        |> Seq.sortBy snd
        |> Seq.truncate 3
        |> Seq.map (fst >> int)
        |> Seq.reduce (*)
