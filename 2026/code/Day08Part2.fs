namespace _2026

open System

module Day08Part2=

    let runWithOffset (input: seq<string>, offset:int64) =
        
        let lines = Seq.toArray input

        let getNumber (line: string): int64 =
            let section = Seq.toArray (line.Split(": "))
            int64 section[1]

        let start = getNumber lines[1] + offset
        let passwordLength = int (getNumber lines[2])
        let positions = Array.init passwordLength (fun i -> start + int64 i)

        let seed =
            let section = Seq.toArray (lines[0].Split(": "))
            section[1]
            |> Seq.toArray

        let seedLength = seed |> Array.length |> int64 

        let hopback (p: int64) : int64 =
            let lengthAfter (n: int64) =
                seedLength + (n * (n + 1L)) / 2L

            // Initial estimate from solving n*(n+1)/2 >= p - seedLength
            let approxN =
                let delta = float (p - seedLength)
                let est = (-1.0 + sqrt (1.0 + 8.0 * delta)) / 2.0
                max 1L (int64 (ceil est))

            // Adjust in exact int64 so lengthAfter (n - 1) < p <= lengthAfter n
            let mutable n = approxN
            while lengthAfter (n - 1L) >= p do
                n <- n - 1L
            while lengthAfter n < p do
                n <- n + 1L

            let lengthBefore = seedLength + ((n - 1L) * n) / 2L
            let slotInChunk = p - lengthBefore
            2L * n - slotInChunk

        let rec traceBack (p: int64) : int64 =
            if p <= seedLength then
                p
            else
                traceBack (hopback p)

        positions
        |> Array.map (traceBack >> (fun p -> seed[int p - 1]))
        |> String

    let run (input: seq<string>) =
        runWithOffset (input, 100000000000000L)



