namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day08Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 8 testNumber

    [<Test>]
    member _.Example1() =
        Assert.That(Day08Part1.run(getInput 1), Is.EqualTo("dceacbed"))
