namespace _2026

open System

module Day08Part1 =

    let run (input: seq<string>) =
        
        let lines = Seq.toArray input

        let getNumber (line: string): int =
            let section = Seq.toArray (line.Split(": "))
            int section[1]

        let start = getNumber lines[1]
        let passwordLength = getNumber lines[2]
        let stopPosition = start + passwordLength - 1

        let seed =
            let section = Seq.toArray (lines[0].Split(": "))
            section[1]
            |> Seq.toArray

        let mutable counter = 1

        let rec getPassword (currArray: array<char>, counter: int) =
            let endPos = stopPosition - counter
            if Array.length currArray > endPos then
                String(currArray[start - counter .. endPos])
            else
                let newArray =
                    currArray
                    |> Array.take counter
                    |> Array.rev
                    |> Array.append currArray
                    |> Array.tail
                
                getPassword (newArray, (counter + 1))

        getPassword (seed, 1)


