namespace _2026

open System

module Day09Part1 =

    let getArray (input: seq<string>) =

        let arrays = input |> Seq.map (Array.ofSeq) |> Array.ofSeq
        Array2D.init arrays.Length arrays.[0].Length (fun i j -> arrays.[i].[j])


    let calculateTime(input: char[,]) =

        let verticalSize = Array2D.length1 input
        let horizontalSize = Array2D.length2 input

        let getBaseValue(c: char) =
            match c with
            | '|' -> 2L
            | '-' -> 3L
            | 'F' -> 5L
            | '7' -> 7L
            | 'L' -> 11L
            | 'J' -> 13L
            | _ -> 0L
        
        let getPositionFactor(row: int, col: int) =
            1L + int64 row + int64 col * 1000L

        let getCombinedValue(value: char, row: int, col: int) =
            (getBaseValue value) * (getPositionFactor (row, col))

        input
        |> Array2D.mapi (fun row col value -> getCombinedValue(value, row, col))
        |> Seq.cast<int64>
        |> Seq.sum