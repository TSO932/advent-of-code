namespace _2026

open System

module Day01Part1 =

    let run (input: seq<string>) =

        input
        |> Seq.groupBy id
        |> Seq.sortByDescending  (fun (_, a) -> Seq.length a)
        |> Seq.windowed 3
        |> Seq.head
        |> Seq.map (fst >> int)
        |> Seq.fold (*) 1
