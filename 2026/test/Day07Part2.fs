namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day07Part2 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 7 testNumber

    [<Test>]
    [<Ignore("Not implemented")>]
    member _.Example1() =
        Assert.That(Day07Part2.run(getInput 1), Is.EqualTo("10185,13797"))
