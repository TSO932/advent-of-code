namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day11Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 11 testNumber

    [<Test>]
    member _.Example1() =
        Assert.That(Day11Part1.run(getInput 1), Is.EqualTo(3545))

