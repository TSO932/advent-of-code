namespace _2026

open System

module Day09Part1 =

    let getArray (input: seq<string>) =

        let arrays = input |> Seq.map (Array.ofSeq) |> Array.ofSeq
        Array2D.init arrays.Length arrays.[0].Length (fun i j -> arrays.[i].[j])


    let calculateTime(input: char[,]) =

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

        
    let countDamagedTiles (input: char[,]) =

        input
        |> Seq.cast<char>
        |> Seq.sumBy (fun c -> if c = '.' then 1 else 0)

    let fixTiles (input: char[,]) =

        let verticalSize = Array2D.length1 input
        let horizontalSize = Array2D.length2 input

        let tryGet r c =
            if r >= 0 && r < verticalSize && c >= 0 && c < horizontalSize then
                Some input[r, c]
            else
                None

        let fixTile value row col =
            let isDownFromTop =
                match tryGet (row - 1) col with
                | Some ('|' | 'F' | '7') -> true
                | _ -> false

            let isUpFromBottom =
                match tryGet (row + 1) col with
                | Some ('|' | 'L' | 'J') -> true
                | _ -> false

            let isAcrossFromLeft =
                match tryGet row (col - 1) with
                | Some ('-' | 'F' | 'L') -> true
                | _ -> false

            let isAcrossFromRight =
                match tryGet row (col + 1) with
                | Some ('-' | '7' | 'J') -> true
                | _ -> false

            let isNotDown =
                match tryGet (row - 1) col with
                | Some ('.' | 'F' | '7' | '|') -> false
                | _ -> true

            let isNotUp =
                match tryGet (row + 1) col with
                | Some ('.' | 'J' | 'L' | '|') -> false
                | _ -> true

            let isNotLeft =
                match tryGet row (col - 1) with
                | Some ('.' | 'F' | 'L' | '-') -> false
                | _ -> true

            let isNotRight =
                match tryGet row (col + 1) with
                | Some ('.' | 'J' | '7'| '-') -> false
                | _ -> true
            
            if value <> '.' then
                value
            elif (isDownFromTop && isUpFromBottom) || (isNotLeft && isNotRight) then
                '|'
            elif isAcrossFromLeft && isAcrossFromRight || (isNotDown && isNotUp) then
                '-'
            elif isUpFromBottom && isAcrossFromRight || (isNotDown && isNotLeft) then
                'F'
            elif isUpFromBottom && isAcrossFromLeft || (isNotDown && isNotRight) then
                '7'
            elif isDownFromTop && isAcrossFromRight || (isNotUp && isNotLeft) then
                'L'
            elif isDownFromTop && isAcrossFromLeft || (isNotUp && isNotRight) then
                'J'
            else
                '.'

        input |> Array2D.mapi (fun row col value -> fixTile value row col)

    let rec fixAllTiles (input: char[,]) =
        let initialCount = countDamagedTiles input

        let fixedBoard = fixTiles input

        if countDamagedTiles fixedBoard = initialCount then
            fixedBoard
        else
            fixAllTiles fixedBoard

    let run (input: seq<string>) =
        input
        |> getArray
        |> fixAllTiles
        |> calculateTime