namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day10Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 10 testNumber

    let assertInvalidRegion (input: seq<string>) (expectedMessage: string) =
        let error =
            Assert.Throws<ArgumentException>(fun () ->
                Day10Part1.run(input) |> ignore)

        Assert.That(error.Message, Is.EqualTo(expectedMessage))

    [<Test>]
    member _.Example1() =
        Assert.That(Day10Part1.run(getInput 1), Is.EqualTo(48384L))

    [<Test>]
    member _.NoWayHome() =
        let input =
            [|
                "#####"
                "#@..#"
                "#.###"
                "#.#.#"
                "##.S#"
            |]
        assertInvalidRegion input "Robot cannot find a path to shelter."

    [<Test>]
    member _.RegionWithoutRobots() =
        let input = [| "#####"; "#...#"; "#..S#"; "#####" |]
        assertInvalidRegion input "Region must contain at least one robot."

    [<Test>]
    member _.RegionWithoutShelters() =
        let input = [| "#####"; "#@..#"; "#...#"; "#####" |]
        assertInvalidRegion input "Region must contain at least one shelter."

    [<Test>]
    member _.UnevenRobotShelterCounts() =
        let input = [| "#####"; "#@..#"; "#...#"; "#.SS#"; "#####" |]
        assertInvalidRegion input "Region must contain the same number of robots and shelters."

