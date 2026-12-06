namespace _2026

open System
open System.Text.RegularExpressions

module Day04Part1 =

    let isValid ((barcode: string), (pattern: string)) =

        let toString (chars: char[]) = String(chars)

        let sectionLength = pattern.Length
        let lengthWithPadding = ((barcode.Length + sectionLength - 1 ) / sectionLength) * sectionLength

        barcode.Replace("?", ".").PadRight(lengthWithPadding, '.')
        |> Seq.chunkBySize sectionLength
        |> Seq.map toString
        |> Seq.forall (fun section -> Regex.IsMatch(pattern, section))

    let allCoveringTuples (x: int) (items: Set<'T>) : 'T list list when 'T : comparison =
        if x < items.Count then
            []
        else
            let rec build (remainingLen: int) (seen: Set<'T>) (current: 'T list) =
                let missingCount = items.Count - seen.Count
                if remainingLen < missingCount then
                    [] // Impossible to include all remaining items in remainingLen slots
                elif remainingLen = 0 then
                    [ List.rev current ]
                else
                    [ for item in items do
                        yield! build (remainingLen - 1) (seen.Add item) (item :: current) ]

            build x Set.empty []

    let getLength (input: string) =
        
        let colours =
            input
            |> Seq.filter ((<>) '?')
            |> Set.ofSeq
            
        if Set.count colours = 0 then
            1
        else
            let rec getLen startLength:int =

                let matchFound =
                    allCoveringTuples startLength colours
                    |> List.exists (fun pattern -> isValid (input, String.Concat pattern))
            
                if matchFound then
                    startLength
                else getLen (startLength + 1)

            getLen (Set.count colours)

    let run (input: seq<string>) =

        Seq.sumBy getLength input