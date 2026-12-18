namespace _2026

open System
open System.Collections.Generic

module Day05Part2 =

    let private memoizeOperate (operation: Day05Part1.Instruction -> int64 -> int64) =
        let cache = Dictionary<Day05Part1.Instruction * int64, int64>()

        fun instruction x ->
            match cache.TryGetValue((instruction, x)) with
            | true, result -> result
            | false, _ ->
                let result = operation instruction x
                cache.Add((instruction, x), result)
                result

    let operate =
        memoizeOperate (fun (instruction: Day05Part1.Instruction) (x: int64) ->
            let candidate = Day05Part1.operate instruction x
            if candidate >= 10000 then
                x
            else
                candidate)

    let operateSet (instructions:seq<Day05Part1.Instruction>) (values:seq<int64>) : seq<int64> =
        instructions
        |> Seq.collect (fun inst -> values |> Seq.map (fun v -> operate inst v))
        |> Seq.distinct

    let pressButtons (instructions: seq<Day05Part1.Instruction>) : int64 =

        let insts = Seq.toArray instructions
        let foundNumbers = HashSet<int64>()
        foundNumbers.Add(0L) |> ignore

        let rec loop (frontier: int64 array) : int64 =

            if frontier.Length = 0 then
                Seq.sum foundNumbers
            else
                let nextFrontier =
                    frontier
                    |> operateSet insts
                    |> Seq.filter (fun number -> foundNumbers.Add(number))
                    |> Seq.toArray

                loop nextFrontier

        loop [| 0L |]


    let run (input: string) =
        input
        |> Day05Part1.parseInput
        |> pressButtons
