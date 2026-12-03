namespace _2026

open System

module Day03Part1 =

    let run (input: seq<string>) =
        
        let arrays = input |> Seq.map (Array.ofSeq) |> Array.ofSeq
        let forest = Array2D.init arrays.Length arrays.[0].Length (fun i j -> arrays.[i].[j])

        let forestPatch x y =
            forest[x.., y..]

        let countSquares (patch: char[,]) : int =
            if not (patch.[0, 0] = '#') then
                0
            else
                let isSquare i = (patch.[i, 0] = '#') && (patch.[0, i] = '#') && (patch.[i, i] = '#')

                let maxLength = min (Array2D.length1 patch) (Array2D.length2 patch)
                seq {1 .. maxLength - 1}
                |> Seq.filter isSquare
                |> Seq.length

        forest
        |> Array2D.mapi (fun v h _ -> forestPatch h v)
        |> Seq.cast<char[,]>
        |> Seq.sumBy countSquares
