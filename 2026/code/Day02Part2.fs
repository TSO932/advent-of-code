namespace _2026

open System

module Day02Part2 =

    let run (input: string) =
    
        let longbow = "rvbgyo"
        let gap = Map.ofSeq (Seq.zip longbow (seq { 0 .. Seq.length longbow }))

        input
        |> Seq.sortBy (fun x -> gap[x])
        |> Seq.toArray
        |> System.String
        |> Day02Part1.run

