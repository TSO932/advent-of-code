namespace _2026

open System

module Day01Part1 =

    let run (input: seq<string>) =

        input
        |> Seq.countBy id
        |> Seq.sortByDescending snd
        |> Seq.truncate 3
        |> Seq.map (fst >> int)
        |> Seq.reduce (*)
