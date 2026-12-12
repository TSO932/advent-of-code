namespace _2026

open System
open System.Collections.Generic

module Day12Part1 =

    let recursiveRooms = Dictionary<char, char[,]>()
    let mundaneRooms = Dictionary<char, char[,]>()

    let splitByBlankLine (input: seq<string>) : seq<string seq> = seq {

        let lines = Seq.toArray input
        let mutable currentPosition = 0
        let numberOfLines = lines.Length

        while currentPosition < numberOfLines do
            let chunk = List<string>()
            let mutable splitHere = false

            while currentPosition < numberOfLines && not splitHere do
                if String.IsNullOrEmpty lines[currentPosition] then
                    splitHere <- true
                else
                    chunk.Add(lines[currentPosition])

                currentPosition <- currentPosition + 1

            if chunk.Count > 0 then
                yield chunk
    }

    let parseInput ( input: string seq ) =

        let getRoom(input: (string seq) seq) =

            let roomArray = Seq.toArray input
            let roomName = (Seq.exactlyOne roomArray[0])[6]
            
            let getGrid( lines: string seq ) =
                let arrays = lines |> Seq.map (Array.ofSeq) |> Array.ofSeq
                Array2D.init arrays.Length arrays.[0].Length (fun i j -> arrays.[i].[j])

            recursiveRooms.Add(roomName, getGrid roomArray[1])
            mundaneRooms.Add(roomName, getGrid roomArray[2])

        input
        |> splitByBlankLine
        |> Seq.chunkBySize 3
        |> Seq.iter getRoom

    let expandRoom (startRoom : char[,]) (rooms : Dictionary<char, char[,]>) =

        let height = Array2D.length1 startRoom
        let width  = Array2D.length2 startRoom

        let biggerRoom = Array2D.create (height * height) (width * width) '.'

        let fillRoom r1 c1 v1 =
            rooms[v1]
            |> Array2D.iteri (fun r2 c2 v2 -> biggerRoom[r1 * height + r2, c1 * width + c2] <- v2 )

        startRoom
        |> Array2D.iteri fillRoom

        biggerRoom

    let rec recusiveExpansion (startRoom : char[,]) (expCount : int64) =
        if expCount > 0 then
            recusiveExpansion (expandRoom startRoom recursiveRooms) (expCount - 1L)
        else 
            startRoom


    let run (input: seq<string>) =

        parseInput input
        printfn "mundaneRooms %A" mundaneRooms['t']
        printfn "recursiveRooms %A" recursiveRooms['9']

        recusiveExpansion recursiveRooms['T'] 2L
 