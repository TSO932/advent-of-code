namespace _2026

open System
open System.Collections.Generic

module Day06Part1 =

    let run (input: seq<string>) =

        let connectionCount = Dictionary<string, int>()

        let incrementBy lightId n =
            match connectionCount.TryGetValue(lightId) with
            | true, value -> connectionCount[lightId] <- connectionCount[lightId] + n
            | false, _ -> connectionCount.Add(lightId, n)

        let parseLine(inputLine:string) =

            let lights = inputLine.Split([|'-'; ','|])
        
            lights
            |> Seq.tail
            |> Seq.iter (fun lightId -> incrementBy lightId 1)

            lights
            |> Seq.head
            |> fun lightId -> incrementBy lightId (Seq.length lights - 1)

        input
        |> Seq.iter parseLine

        let mostConnectedLight = 
            connectionCount
            |> Seq.maxBy (fun entry -> entry.Value)

        mostConnectedLight.Key
        |> Int32.Parse