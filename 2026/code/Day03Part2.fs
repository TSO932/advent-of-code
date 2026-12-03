namespace _2026

open System.Collections.Generic

module Day03Part2 =

    let run (input: seq<string>) =
        let points = ResizeArray<int * int>()
        let lookup = HashSet<int * int>()

        input
        |> Seq.iteri (fun y line ->
            line
            |> Seq.iteri (fun x c ->
                if c = '#' then
                    let pt = (x, y)
                    points.Add(pt)
                    lookup.Add(pt) |> ignore))

        let n = points.Count
        let mutable edgeMatches = 0

        for i = 0 to n - 1 do
            let (x1, y1) = points[i]
            for j = 0 to n - 1 do
                if i <> j then
                    let (x2, y2) = points[j]
                    let dx = x2 - x1
                    let dy = y2 - y1
                    let p3 = (x2 - dy, y2 + dx)
                    let p4 = (x1 - dy, y1 + dx)

                    if lookup.Contains(p3) && lookup.Contains(p4) then
                        edgeMatches <- edgeMatches + 1

        edgeMatches / 4