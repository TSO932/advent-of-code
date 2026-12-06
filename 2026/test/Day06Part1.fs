namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day06Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 6 testNumber

    [<Test>]
    member _.Example01() =
        Assert.That(Day06Part1.run(getInput 1), Is.EqualTo(6))