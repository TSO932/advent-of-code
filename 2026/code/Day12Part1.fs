namespace _2026

open System
open System.Collections.Generic

module Day12Part1 =

    type SquarePath = {
        name: string
        leftRight: int64 option
        topBottom: int64 option
        leftUp: int64 option
        leftDown: int64 option
        topRight: int64 option
        bottomRight: int64 option
    }

    type Pos = int * int

    let recursiveRooms = Dictionary<char, char[,]>()
    let mundaneRooms = Dictionary<char, char[,]>()

    let private manhattan (r1, c1) (r2, c2) =
        abs (r1 - r2) + abs (c1 - c2)

    /// Shortest step count from startPos to finishPos on grid, avoiding '#' walls.
    let shortestPath (grid: char[,]) (startPos: Pos) (finishPos: Pos) : int option =
        let rows = Array2D.length1 grid
        let cols = Array2D.length2 grid
        let closed = HashSet<Pos>()
        let openQueue = PriorityQueue<Pos * int, int * int>()
        let directions = [ (-1, 0); (1, 0); (0, -1); (0, 1) ]

        let enqueue pos steps =
            let h = manhattan pos finishPos
            openQueue.Enqueue((pos, steps), (steps + h, h))

        let rec search () =
            if openQueue.Count = 0 then None
            else
                let pos, steps = openQueue.Dequeue()
                if closed.Contains(pos) then search ()
                elif pos = finishPos then Some steps
                else
                    closed.Add(pos) |> ignore
                    let r, c = pos
                    for dr, dc in directions do
                        let nr, nc = r + dr, c + dc
                        let nextPos = (nr, nc)
                        if nr >= 0 && nr < rows && nc >= 0 && nc < cols
                           && grid[nr, nc] <> '#'
                           && not (closed.Contains(nextPos)) then
                            enqueue nextPos (steps + 1)
                    search ()

        enqueue startPos 0
        search ()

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
        recursiveRooms.Clear()
        mundaneRooms.Clear()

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

    let processMundaneRoom (roomName : char) : SquarePath =
        let room = mundaneRooms[roomName]
        let height = Array2D.length1 room
        let width = Array2D.length2 room
        let none = {
            name = string roomName
            leftRight = None
            topBottom = None
            leftUp = None
            leftDown = None
            topRight = None
            bottomRight = None
        }

        let isSimplePattern =

            let isSquareWithOddSideLength = height = width && height % 2 <> 0
                
            if not isSquareWithOddSideLength then
                false
            else
                let leftmostCol = Array.init height (fun r -> room[r, 0])
                let rightmostCol = Array.init height (fun r -> room[r, width - 1])
                let topRow = Array.init width (fun c -> room[0, c])
                let bottomRow = Array.init width (fun c -> room[height - 1, c])

                let holesInMiddleOfWalls (wall: char[]) =
                    let halfway = wall.Length / 2
                    wall
                    |> Seq.mapi (fun i sq -> sq = (if i = halfway then '.' else '#'))
                    |> Seq.forall id

                holesInMiddleOfWalls leftmostCol &&
                holesInMiddleOfWalls rightmostCol &&
                holesInMiddleOfWalls topRow &&
                holesInMiddleOfWalls bottomRow

        if not isSimplePattern then
            invalidArg "roomName" $"Square {roomName} did not have expected layout."
        else
            let halfway = height / 2
            let last = height - 1
            let left = (halfway, 0)
            let right = (halfway, last)
            let top = (0, halfway)
            let bottom = (last, halfway)

            let distance startPos finishPos =
                shortestPath room startPos finishPos
                |> Option.map (fun steps -> int64 steps + 2L)

            {
                none with
                    leftRight = distance left right
                    topBottom = distance top bottom
                    leftUp = distance left top
                    leftDown = distance left bottom
                    topRight = distance top right
                    bottomRight = distance bottom right
            }

    let private memoizeMundaneRoom (processRoom: char -> SquarePath) =
        let cache = Dictionary<char, SquarePath>()

        fun roomName ->
            match cache.TryGetValue roomName with
            | true, squarePath -> squarePath
            | false, _ ->
                let squarePath = processRoom roomName
                cache.Add(roomName, squarePath)
                squarePath

    let private processRoomPaths (roomName : char) (roomPaths: SquarePath[,]) : SquarePath =
        let rows = Array2D.length1 roomPaths
        let cols = Array2D.length2 roomPaths
        let nodeCount = rows * cols * 4
        let connections = Array.init nodeCount (fun _ -> ResizeArray<int * int64>())

        let node row col side = (row * cols + col) * 4 + side

        let connect first second distance =
            connections[first].Add((second, distance))
            connections[second].Add((first, distance))

        let connectRoute first second distance =
            match distance with
            | Some steps -> connect first second (steps - 2L)
            | None -> ()

        for row in 0 .. rows - 1 do
            for col in 0 .. cols - 1 do
                let path = roomPaths[row, col]
                let top = node row col 0
                let bottom = node row col 1
                let left = node row col 2
                let right = node row col 3

                connectRoute left right path.leftRight
                connectRoute top bottom path.topBottom
                connectRoute left top path.leftUp
                connectRoute left bottom path.leftDown
                connectRoute top right path.topRight
                connectRoute bottom right path.bottomRight

                if row + 1 < rows then
                    connect bottom (node (row + 1) col 0) 1L
                if col + 1 < cols then
                    connect right (node row (col + 1) 2) 1L

        let shortestDistance start finish =
            let distances: int64 option[] = Array.create nodeCount None
            let queue = PriorityQueue<int * int64, int64>()
            distances[start] <- Some 0L
            queue.Enqueue((start, 0L), 0L)

            let mutable result = None
            while queue.Count > 0 && result.IsNone do
                let current, distance = queue.Dequeue()
                match distances[current] with
                | Some best when best = distance ->
                    if current = finish then
                        result <- Some (distance + 2L)
                    else
                        for next, weight in connections[current] do
                            let nextDistance = distance + weight
                            match distances[next] with
                            | Some bestDistance when bestDistance <= nextDistance -> ()
                            | _ ->
                                distances[next] <- Some nextDistance
                                queue.Enqueue((next, nextDistance), nextDistance)
                | _ -> ()
            result

        let lastRow = rows - 1
        let lastCol = cols - 1
        let top = node 0 (cols / 2) 0
        let bottom = node lastRow (cols / 2) 1
        let left = node (rows / 2) 0 2
        let right = node (rows / 2) lastCol 3

        {
            name = string roomName
            leftRight = shortestDistance left right
            topBottom = shortestDistance top bottom
            leftUp = shortestDistance left top
            leftDown = shortestDistance left bottom
            topRight = shortestDistance top right
            bottomRight = shortestDistance bottom right
        }

    let processRecursiveRoom (roomName : char) (loopCount: int) : SquarePath =
        if loopCount < 0 then
            invalidArg "loopCount" "Loop count cannot be negative."

        let cache = Dictionary<char * int, SquarePath>()
        let processRoom = memoizeMundaneRoom processMundaneRoom

        let rec processAtDepth roomName remainingLoops =
            match cache.TryGetValue((roomName, remainingLoops)) with
            | true, squarePath -> squarePath
            | false, _ ->
                let squarePath =
                    if remainingLoops = 0 then
                        recursiveRooms[roomName]
                        |> Array2D.map processRoom
                        |> processRoomPaths roomName
                    else
                        recursiveRooms[roomName]
                        |> Array2D.map (fun nestedRoom -> processAtDepth nestedRoom (remainingLoops - 1))
                        |> processRoomPaths roomName

                cache.Add((roomName, remainingLoops), squarePath)
                squarePath

        processAtDepth roomName loopCount

    let processFirstRecursiveRoom (roomName : char) : SquarePath =
        processRecursiveRoom roomName 0
    
    let run (input: seq<string>) =

        parseInput input
        match (processRecursiveRoom 'T' 8).leftRight with
        | Some distance -> distance - 2L
        | None -> raise (InvalidOperationException("No path found through room from left to right."))