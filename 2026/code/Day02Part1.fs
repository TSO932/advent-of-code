namespace _2026

open System

module Day02Part1 =

    let run (input: string) =

        let rainbow = "roygbv"
        let colour = Map.ofSeq (Seq.zip rainbow (seq { 0 .. Seq.length rainbow }))

        let distance(a, b) =
            let dist = colour[b] - colour[a]
            if dist <= 0 then
                dist + Seq.length rainbow
            else
                dist

        input
        |> Seq.append ['r']
        |> Seq.pairwise
        |> Seq.sumBy distance
