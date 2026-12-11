namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day10Part2 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 10 testNumber

    [<Test>]
    [<Ignore("Not implemented")>]
    member _.Example1() =
        Assert.That(Day10Part2.run(getInput 1), Is.EqualTo(21L * 16L * 34L))
