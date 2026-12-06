namespace _2026

open System
open System.Collections.Generic

module Day06Part1 =

    let run (input: seq<string>) =

        // Section 1 - Build dictionary of connected lights

        let connectedLights = Dictionary<string, seq<string>>()

        let addLights lightA lightB =

            let addLight a b =
                match connectedLights.TryGetValue(a) with
                | true, value -> connectedLights[a] <- Seq.append value (Seq.singleton b)
                | false, _ -> connectedLights.Add(a, Seq.singleton b)

            addLight lightA lightB
            addLight lightB lightA

        let parseLine(inputLine:string) =

            let lights = inputLine.Split([|'-'; ','|])
        
            let firstLight = Seq.head lights

            lights
            |> Seq.tail
            |> Seq.iter (fun thisLight -> addLights thisLight firstLight)

        input
        |> Seq.iter parseLine

        // Section 2 - Peel away onion

        let rec removeOuterRectangle () =

            let edgePieces =
                connectedLights
                |> Seq.filter (fun connectedLights -> Seq.length connectedLights.Value < 4)
                |> Seq.map (fun e -> e.Key)
                |> Seq.toArray

            if edgePieces.Length = 0 then
                ()
            elif edgePieces.Length = connectedLights.Count then
                ()
            else
                edgePieces
                |> Seq.iter (fun light -> connectedLights.Remove(light) |> ignore)

                let lights = Seq.toArray connectedLights.Keys

                for light in lights do
                    connectedLights[light] <-
                        connectedLights[light]
                        |> Seq.filter (fun lght -> not (Array.contains lght edgePieces))

                removeOuterRectangle ()

        removeOuterRectangle ()

        // Section 3 - Return final value

        let mostConnectedLight = 
            connectedLights
            |> Seq.maxBy (fun entry -> Seq.length entry.Value)

        mostConnectedLight.Key
        |> Int32.Parse