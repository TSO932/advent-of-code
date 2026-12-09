namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day08Part2 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 8 testNumber

    [<Test>]
    member _.Example1WithoutPart2Rule() =
        Assert.That(Day08Part2.runWithOffset(getInput 1, 0L), Is.EqualTo("dceacbed"))

    [<Test>]
    member _.Example1() =
        Assert.That(Day08Part2.run(getInput 1), Is.EqualTo("edebcaac"))
