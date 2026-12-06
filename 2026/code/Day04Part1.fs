namespace _2026

open System.Collections.Generic

module Day04Part1 =

    let passesTest (barcode: char[], repeatLength: int) =

        let firstOccurrences = Dictionary<int, char>()

        let isConflict (slot: int) (c: char) : bool =
            if c = '?' then
                false
            else
                match firstOccurrences.TryGetValue(slot) with
                | true, existing -> existing <> c
                | false, _ ->
                    firstOccurrences.Add(slot, c)
                    false

        barcode
        |> Seq.indexed
        |> Seq.exists (fun (i, x) -> isConflict (i % repeatLength) x)
        |> not

    let getLength (input: string) =

        let barcodeLength = input.Length
        let inputCharArray = input.ToCharArray()
    
        let colours =
            inputCharArray
            |> Array.filter ((<>) '?')
            |> Array.distinct

        let distinctColourCount = colours.Length

        if distinctColourCount = 0 then
            1
        else
            let rec getLen startLength:int =

                if startLength = barcodeLength then
                    startLength
                elif passesTest (inputCharArray, startLength) then
                    startLength
                else
                    getLen (startLength + 1)

            getLen distinctColourCount

    let run (input: seq<string>) = 
        Seq.sumBy getLength input