namespace _2026

open System

module Day11Part1 =

    type InstructionSet = {
        isAddTo: bool
        x: int64
        greaterThan: int64
        lessThan: int64
    }

    let run (input: seq<string>) =

        let processInstruction (a: int64) (instruction: InstructionSet) : int64 =

            if a > instruction.greaterThan && a < instruction.lessThan then
                if instruction.isAddTo then
                    a + instruction.x
                else
                    instruction.x - a
            else
                a
            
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
        |> Seq.fold processInstruction 2026L

