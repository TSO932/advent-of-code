namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day12Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 12 testNumber

    let assertSuccessfulRoutes roomName (expected: Day12Part1.SquarePath) =
        Day12Part1.parseInput(getInput 1)

        let actual = Day12Part1.processMundaneRoom roomName
        Assert.That(actual, Is.EqualTo<Day12Part1.SquarePath>(expected))

    [<SetUp>]
    member _.SetUp() =
        Day12Part1.mundaneRooms.Clear()
        Day12Part1.recursiveRooms.Clear()

    [<TearDown>]
    member _.TearDown() =
        Day12Part1.mundaneRooms.Clear()
        Day12Part1.recursiveRooms.Clear()

    [<Test>]
    member _.Example1() =
        Assert.That(Day12Part1.run(getInput 1), Is.EqualTo(19472200L))

    [<Test>]
    member _.ParseInputCanBeCalledRepeatedly() =
        let input = getInput 1
        Day12Part1.parseInput input
        Day12Part1.parseInput input

        Assert.That(Day12Part1.recursiveRooms.Count, Is.EqualTo(4))
        Assert.That(Day12Part1.mundaneRooms.Count, Is.EqualTo(4))

    [<Test>]
    member _.ProcessFirstRecursiveRoomFindsShortestRoutes() =
        Day12Part1.parseInput(getInput 1)

        let actual = Day12Part1.processFirstRecursiveRoom 'T'
        let expected: Day12Part1.SquarePath = {
            name = "T"
            leftRight = Some 42L
            topBottom = None
            leftUp = None
            leftDown = None
            topRight = None
            bottomRight = None
        }

        Assert.That(actual, Is.EqualTo<Day12Part1.SquarePath>(expected))

    [<Test>]
    member _.RecursiveRoomAfterEightLoopsHasExpectedLeftRightDistance() =
        Day12Part1.parseInput(getInput 1)

        let actual = Day12Part1.processRecursiveRoom 'T' 8
        Assert.That(actual.leftRight, Is.EqualTo(Some 19472202L))

    [<Test>]
    member _.InvalidMundaneRoomPatternThrowsArgumentException() =
        Day12Part1.mundaneRooms.Add('X', Array2D.create 3 3 '.')

        let error =
            Assert.Throws<ArgumentException>(fun () ->
                Day12Part1.processMundaneRoom 'X' |> ignore)

        Assert.That(error.Message, Does.Contain("Square X did not have expected layout."))

    [<Test>]
    member _.SuccessfulRoutesForRoomT() =
        assertSuccessfulRoutes 'T' {
            name = "T"
            leftRight = Some 8L
            topBottom = Some 8L
            leftUp = Some 10L
            leftDown = Some 6L
            topRight = Some 6L
            bottomRight = Some 6L
        }

    [<Test>]
    member _.SuccessfulRoutesForRoomt() =
        assertSuccessfulRoutes 't' {
            name = "t"
            leftRight = None
            topBottom = None
            leftUp = None
            leftDown = Some 6L
            topRight = Some 6L
            bottomRight = None
        }

    [<Test>]
    member _.SuccessfulRoutesForRoom9() =
        assertSuccessfulRoutes '9' {
            name = "9"
            leftRight = None
            topBottom = None
            leftUp = None
            leftDown = None
            topRight = None
            bottomRight = None
        }

    [<Test>]
    member _.SuccessfulRoutesForRoom2() =
        assertSuccessfulRoutes '2' {
            name = "2"
            leftRight = None
            topBottom = None
            leftUp = Some 6L
            leftDown = None
            topRight = None
            bottomRight = Some 6L
        }

