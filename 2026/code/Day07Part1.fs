namespace _2026

open System
open System.Collections.Generic

module Day07Part1 =

    let parseList (input: seq<string>) = 
        let absolutePositions = Dictionary<string, int*int>()
        let relativePositions = Dictionary<string, ResizeArray<string * int * int>>()
        let halfwayPositions = Dictionary<string, ResizeArray<string * string>>()

        let addEntry (positions: Dictionary<string, ResizeArray<'entry>>) (key: string) (entry: 'entry) =
            match positions.TryGetValue key with
            | true, entries -> entries.Add(entry)
            | _ ->
                let entries = ResizeArray<'entry>()
                entries.Add(entry)
                positions.Add(key, entries)

        let processLine (line: string[]) =
            match line with
            | [| a; b; c |] ->
                match Int32.TryParse b with
                | true, x ->
                    absolutePositions.Add(a, (x, Int32.Parse c))
                | _ ->
                    addEntry halfwayPositions a (b, c)
            | [| a; b; c; d |] ->
                addEntry relativePositions a (d, Int32.Parse b, Int32.Parse c)
            | _ ->
                invalidArg "input" "Instructions not recognised."

        input
        |> Seq.map (fun inputline -> inputline.Split([|" is "; "at "; "between "; " from "; " and "; ","|], StringSplitOptions.RemoveEmptyEntries))
        |> Seq.iter processLine

        let setPosition key expected =
            match absolutePositions.TryGetValue key with
            | true, actual when actual <> expected ->
                raise (ArgumentException("Incompatible coordinates entered."))
            | true, _ -> ()
            | false, _ -> absolutePositions.Add(key, expected)

        let convertPositions () =

            let rel2abs p2 =
                let remaining = ResizeArray()

                for (p1, dx, dy) in relativePositions[p2] do
                    match absolutePositions.TryGetValue p1, absolutePositions.TryGetValue p2 with
                    | (true, (x1, y1)), _ ->
                        setPosition p2 (x1 + dx, y1 + dy)

                    | _, (true, (x2, y2)) ->
                        setPosition p1 (x2 - dx, y2 - dy)

                    | _ ->
                        remaining.Add((p1, dx, dy))

                if remaining.Count = 0 then relativePositions.Remove p2 |> ignore
                else relativePositions[p2] <- remaining

            let hal2abs p2 =
                let remaining = ResizeArray()

                for (p1, p3) in halfwayPositions[p2] do
                    match absolutePositions.TryGetValue p1,
                          absolutePositions.TryGetValue p2,
                          absolutePositions.TryGetValue p3 with
                    | (true, (x1, y1)), _, (true, (x3, y3)) ->
                        setPosition p2 (x1 + (x3 - x1) / 2, y1 + (y3 - y1) / 2)

                    | (true, (x1, y1)), (true, (x2, y2)), _ ->
                        setPosition p3 (2 * x2 - x1, 2 * y2 - y1)

                    | _, (true, (x2, y2)), (true, (x3, y3)) ->
                        setPosition p1 (2 * x2 - x3, 2 * y2 - y3)

                    | _ -> remaining.Add((p1, p3))

                if remaining.Count = 0 then halfwayPositions.Remove p2 |> ignore
                else halfwayPositions[p2] <- remaining

            Seq.iter rel2abs (relativePositions.Keys |> Seq.toArray)
            Seq.iter hal2abs (halfwayPositions.Keys |> Seq.toArray)

        let rec convertAllPositions () =
            let absCount = absolutePositions.Count
            convertPositions ()

            if absCount < absolutePositions.Count then               
                convertAllPositions ()
              
        convertAllPositions ()

        // printfn "ABS %i %A" (absolutePositions.Count) absolutePositions
        // printfn "REL %i %A" (relativePositions.Count) relativePositions
        // printfn "HAL %i %A" (halfwayPositions.Count) halfwayPositions

        absolutePositions

    let run (input: seq<string>) = 
        let positions = parseList input
        let x, y = positions["SHOVEL"]
        x.ToString() + "," + y.ToString()