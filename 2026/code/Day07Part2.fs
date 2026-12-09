namespace _2026

open System
open System.Collections.Generic

module Day07Part2 =

    let run (input: seq<string>) = 
        let positions = Day07Part1.parseList input
        let x, y = positions["X"]
        x.ToString() + "," + y.ToString()