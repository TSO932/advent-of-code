namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day07Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 7 testNumber

    [<Test>]
    member _.Example1() =
        Assert.That(Day07Part1.run(getInput 1), Is.EqualTo("10185,13797"))

    [<Test>]
    member _.RepeatedHalfwayPosition() =
        let input =
            [|
                "A is at 10,20"
                "B is at 12,22"
                "C is at 20,30"
                "D is at 2,12"
                "MID is between A and B"
                "MID is between C and D"
                "SHOVEL is +5,+7 from MID"
            |]

        Assert.That(Day07Part1.run input, Is.EqualTo("16,28"))

    [<Test>]
    member _.RepeatedRelativePosition() =
        let input =
            [|
                "A is at 10,20"
                "C is at 11,22"
                "B is +2,+3 from A"
                "B is +1,+1 from C"
                "SHOVEL is +5,+7 from B"
            |]

        Assert.That(Day07Part1.run input, Is.EqualTo("17,30"))

    [<Test>]
    member _.BetweenRulesInferMissingEndpoint() =
        let input =
            [|
                "A is at 10,20"
                "MID1 is at 15,25"
                "D is at 2,12"
                "MID2 is at 11,21"
                "MID1 is between A and B"
                "MID2 is between C and D"
                "SHOVEL is between B and C"
            |]

        Assert.That(Day07Part1.run input, Is.EqualTo("20,30"))