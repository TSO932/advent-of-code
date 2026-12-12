namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day12rt1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 12 testNumber

    [<Test>]
    member _.Example1() =
        Assert.That(Day12Part1.run(getInput 1), Is.EqualTo(19472200L))

