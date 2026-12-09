namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day09Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 9 testNumber

    let calcTime(input: seq<string>) =
        input
        |> Day09Part1.getArray
        |> Day09Part1.calculateTime

    [<Test>]
    member _.CalculateTimeExample1() =
        Assert.That(calcTime(getInput 3), Is.EqualTo(50104L))

    [<Test>]
    member _.CalculateTimeExample2() =
        Assert.That(calcTime(getInput 5), Is.EqualTo(1853455L))