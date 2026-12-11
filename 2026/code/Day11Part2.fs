namespace _2026

open System

module Day11Part2 =

    type InstructionSet = {
        isAddTo: bool
        x: int64
        greaterThan: int64
        lessThan: int64
    }

    let dedupeRanges (ranges: (int64 * int64) array) : (int64 * int64) array =
        if Array.isEmpty ranges then
            [||]
        else
            let folder (acc: (int64 * int64) list) (nextStart, nextEnd) =
                match acc with
                | [] -> [ (nextStart, nextEnd) ]
                | (curStart, curEnd) :: rest ->
                    if nextStart <= curEnd + 1L then
                        (curStart, max curEnd nextEnd) :: rest
                    else
                        (nextStart, nextEnd) :: acc

            ranges
            |> Array.sortBy fst
            |> Array.fold folder []
            |> List.rev
            |> List.toArray

    let sumRanges (ranges: (int64 * int64) array) : int64 =
        ranges
        |> dedupeRanges
        |> Seq.sumBy (fun (start, finish) -> finish - start + 1L)

    let private clampRange (minVal: int64) (maxVal: int64) ((a, b): int64 * int64) : (int64 * int64) option =
        let lo = max minVal (min a b)
        let hi = min maxVal (max a b)
        if lo <= hi then Some (lo, hi) else None

    let unprocessInstruction ((rStart, rEnd): int64 * int64) (instruction: InstructionSet) : (int64 * int64) array =
        let invert (result: int64) : int64 =
            if instruction.isAddTo then
                result - instruction.x
            else
                instruction.x - result

        let mappedLo = min (invert rStart) (invert rEnd)
        let mappedHi = max (invert rStart) (invert rEnd)

        let hasGreaterThan = instruction.greaterThan <> Int64.MinValue
        let hasLessThan = instruction.lessThan <> Int64.MaxValue

        if not hasGreaterThan && not hasLessThan then
            // Unconditional instruction: every value came from applying the inverse
            [| (mappedLo, mappedHi) |]
        elif hasGreaterThan then
            // Forward condition: acc > Y  <=>  acc >= Y + 1
            // True branch (pre-acc >= Y + 1) came from `invert`; false branch (pre-acc <= Y) stayed `r`
            let fromTrueBranch = clampRange (instruction.greaterThan + 1L) Int64.MaxValue (mappedLo, mappedHi)
            let fromFalseBranch = clampRange Int64.MinValue instruction.greaterThan (rStart, rEnd)
            [|
                yield! Option.toArray fromTrueBranch
                yield! Option.toArray fromFalseBranch
            |]
        else
            // Forward condition: acc < Y  <=>  acc <= Y - 1
            // True branch (pre-acc <= Y - 1) came from `invert`; false branch (pre-acc >= Y) stayed `r`
            let fromTrueBranch = clampRange Int64.MinValue (instruction.lessThan - 1L) (mappedLo, mappedHi)
            let fromFalseBranch = clampRange instruction.lessThan Int64.MaxValue (rStart, rEnd)
            [|
                yield! Option.toArray fromTrueBranch
                yield! Option.toArray fromFalseBranch
            |]

    let run (input: seq<string>) =
        let unprocessInstructions (ranges: (int64 * int64) array) (instruction: InstructionSet) : (int64 * int64) array =

            ranges
            |> Array.collect (fun range -> unprocessInstruction range instruction)
            |> dedupeRanges

        let parseLine (line:string) =

            let segments =
                line
                    .Replace("acc = ", "")
                    .Replace(" - acc", " A")
                    .Replace("acc +", "")
                    .Replace(" if acc ", " ")
                    .Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries)

            let x = Int64.Parse(segments[0])
            let isAddTo = segments.Length = 1 || segments[1] <> "A"
  
            let (greaterThan, lessThan) =

                let getCondition (symbol, value) =
                    let value = Int64.Parse(value)

                    if symbol = ">" then
                        (value, Int64.MaxValue)
                    else
                        (Int64.MinValue, value)

                match segments with
                | [| _; b; c |] ->
                    getCondition(b, c)

                | [| _; _; c; d|] ->
                    getCondition(c, d)

                | _ ->
                    (Int64.MinValue, Int64.MaxValue)

            {
                isAddTo = isAddTo
                x = x
                greaterThan = greaterThan
                lessThan = lessThan
            }

        input
        |> Seq.map parseLine
        |> Seq.rev
        |> Seq.fold unprocessInstructions [|(2026L, 2026L)|]
        |> sumRanges