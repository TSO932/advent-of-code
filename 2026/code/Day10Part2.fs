namespace _2026

open System
open System.Collections.Generic

module Day10Part2 =

    [<CustomEquality; CustomComparison>]
    type SquareScore = {
        distFromRobot: int
        distToShelter: int
    }
    with
        override this.Equals(other: obj) =
            match other with
            | :? SquareScore as score ->
                this.distFromRobot = score.distFromRobot &&
                this.distToShelter = score.distToShelter
            | _ -> false

        override this.GetHashCode() =
            hash (this.distFromRobot, this.distToShelter)

        member this.CompareTo(other: SquareScore) =
            let thisTotalDistance = this.distFromRobot + this.distToShelter
            let otherTotalDistance = other.distFromRobot + other.distToShelter

            if thisTotalDistance <> otherTotalDistance then
                compare thisTotalDistance otherTotalDistance
            else
                compare this.distToShelter other.distToShelter

        interface IComparable with
            member this.CompareTo(other: obj) =
                match other with
                | :? SquareScore as score -> this.CompareTo(score)
                | _ -> invalidArg (nameof other) "Object is not a SquareScore"

        interface IComparable<SquareScore> with
            member this.CompareTo(other: SquareScore) =
                if isNull (box other) then
                    1
                else
                    this.CompareTo(other)

    let getArray (input: seq<string>) : char[,] array =
        // These List.rev steps preserve the input order. Retained in the code but not actually needed for the solution
        // The path distances are unchanged by flipping a region vertically and/or horizontally
        let chunks, current =
            input
            |> Seq.toArray
            |> Array.fold (fun (acc: string list list, current: string list) line ->
                if String.IsNullOrWhiteSpace(line) then
                    let nextAcc =
                        if List.isEmpty current then acc
                        else (List.rev current) :: acc
                    nextAcc, []
                else
                    acc, line :: current
            ) ([], [])

        let regions =
            (if List.isEmpty current then chunks
             else (List.rev current) :: chunks)
            |> List.rev

        regions
        |> List.map (fun region ->
            let rows =
                region
                |> List.map Array.ofSeq
                |> List.toArray

            Array2D.init rows.Length rows.[0].Length (fun i j -> rows.[i].[j]))
        |> List.toArray

    let private splitGridOnVerticalWall (grid: char[,]) : char[,] array =
        let rows = Array2D.length1 grid
        let cols = Array2D.length2 grid

        let wallCols =
            [ 0 .. cols - 1 ]
            |> List.filter (fun c ->
                [ 0 .. rows - 1 ] |> List.forall (fun r -> grid.[r, c] = '#'))

        match wallCols with
        | [] ->
            raise (ArgumentException("Region does not contain a full vertical '#' wall."))
        | _ ->
            let boundaries = [ -1 ] @ wallCols @ [ cols ]

            boundaries
            |> List.pairwise
            |> List.choose (fun (leftWall, rightWall) ->
                let startCol = leftWall + 1
                let width = rightWall - startCol

                if width <= 0 then
                    None
                else
                    Some (Array2D.init rows width (fun r c -> grid.[r, startCol + c])))
            |> List.toArray

    let private calculateGrid (grid: char[,]) =
        let rows = Array2D.length1 grid
        let cols = Array2D.length2 grid

        let getLocations (c: char) =
            grid
            |> Array2D.mapi (fun row col value -> value = c, row, col)
            |> Seq.cast<bool * int * int>
            |> Seq.choose (fun (matches, row, col) ->
                if matches then Some(row, col) else None)

        let robot = getLocations('@') |> Seq.exactlyOne

        let rocks =
            getLocations('#')
            |> HashSet

        let shelter = getLocations('S') |> Seq.exactlyOne

        let closedSquares = HashSet<int * int>()

        let manhattanDistance (r1, c1) (r2, c2) =
            abs (r1 - r2) + abs (c1 - c2)

        let openSquares = PriorityQueue<(int * int) * int, SquareScore>()

        let addSquare (pos: int * int) (distanceWalked: int) =
            let priority = {
                distFromRobot = distanceWalked
                distToShelter = manhattanDistance pos shelter
            }

            openSquares.Enqueue((pos, distanceWalked), priority)

        let directions = [ (-1, 0); (1, 0); (0, -1); (0, 1) ]

        let getNextSteps (r, c) distanceWalked =
            directions
            |> List.choose (fun (dr, dc) ->
                let nr, nc = r + dr, c + dc
                let candidate = (nr, nc)
                let inBounds = nr >= 0 && nr < rows && nc >= 0 && nc < cols
                let isRock = rocks.Contains(candidate)
                let isClosed = closedSquares.Contains(candidate)

                if inBounds && not isRock && not isClosed then
                    Some candidate
                else
                    None)
            |> List.iter (fun candidate ->
                addSquare candidate (distanceWalked + 1))

        let rec findShortestDistance() : int =
            if openSquares.Count = 0 then
                raise (ArgumentException("Robot cannot find a path to shelter."))

            let bestPosition, distanceWalked = openSquares.Dequeue()

            if closedSquares.Contains(bestPosition) then
                findShortestDistance ()
            else
                closedSquares.Add(bestPosition) |> ignore

                if bestPosition = shelter then
                    distanceWalked
                else
                    getNextSteps bestPosition distanceWalked
                    findShortestDistance ()

        addSquare robot 0
        findShortestDistance ()


    let private calculateRegion (region: char[,]) : int64 =
        region
        |> splitGridOnVerticalWall
        |> Array.map calculateGrid
        |> Array.max
        |> int64

    let run (input: seq<string>) =
        getArray input
        |> Array.map calculateRegion
        |> Array.fold (*) 1L