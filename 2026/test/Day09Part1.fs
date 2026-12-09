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
        Assert.That(calcTime(getInput 51), Is.EqualTo(290521L))

    [<Test>]
    member _.CalculateTimeExample2() =
        Assert.That(calcTime(getInput 2), Is.EqualTo(50104L))

    [<Test>]
    member _.CalculateTimeExample3() =
        Assert.That(calcTime(getInput 53), Is.EqualTo(1853455L))

    [<Test>]
    member _.CountDamagedTiles() =

        let actualResult =
            getInput 1
            |> Day09Part1.getArray
            |> Day09Part1.countDamagedTiles

        Assert.That(actualResult, Is.EqualTo(30))

    [<Test>]
    member _.FixAllTiles() =

        let actualResult =
            getInput 1
            |> Day09Part1.getArray
            |> Day09Part1.fixAllTiles

        let expectedResult =
            getInput 51
            |> Day09Part1.getArray

        Assert.That(actualResult, Is.EqualTo(expectedResult))

    [<Test>]
    member _.Example1() =
        Assert.That(Day09Part1.run(getInput 1), Is.EqualTo(290521L))
 
    [<Test>]
    member _.Example2() =
        Assert.That(Day09Part1.run(getInput 2), Is.EqualTo(50104L))

    [<Test>]
    member _.Example3() =
        Assert.That(Day09Part1.run(getInput 3), Is.EqualTo(1853455L))