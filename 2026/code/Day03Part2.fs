namespace _2026

open System

module Day03Part2 =

    let run (input: seq<string>) =
        
        let trees =
            input
            |> Seq.mapi (fun y line -> line |> Seq.mapi (fun x c -> (c = '#', (x, y))))
            |> Seq.concat
            |> Seq.filter fst
            |> Seq.map snd

        let setsOfFour =
            trees
            |> Seq.map (fun p1 -> trees
                                    |> Seq.map (fun p2 -> trees
                                                            |> Seq.map (fun p3 -> trees
                                                                                    |> Seq.map (fun p4 -> (p1, p2, p3, p4)))))
            |> Seq.concat
            |> Seq.concat
            |> Seq.concat        

        let isSquare (p1, p2, p3, p4) =

            let getDist (x1, y1) (x2, y2) =
                (pown (x2 - x1) 2) + (pown (y2 - y1) 2)

            let dists =
                [|
                getDist p1 p2
                getDist p1 p3
                getDist p1 p4
                getDist p2 p3
                getDist p2 p4
                getDist p3 p4
                |]
                |> Array.sort   

            dists[0] > 0 // no duplicate points

            && dists[0] =  dists[1]
            && dists[0] =  dists[2]
            && dists[0] =  dists[3] // four equal sizes

            && dists[4] =  dists[5] // two equal diagonals

        setsOfFour
        |> Seq.filter isSquare
        |> Seq.length
        |> fun x -> x / 24
