namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day05Part2 () =

    let makeInstruction operation a b : Day05Part1.Instruction = {
        operation = operation
        a = a
        b = b
    }

    [<Test>]
    member _.Example() =
        let actual = Day05Part2.run "[9] [*9] [/2] [1->9] [oct] [bksp]"

        Assert.That(actual, Is.EqualTo(35332647L))

    [<Test>]
    member _.Example1() =
        let instruction = makeInstruction Day05Part1.Operation.Multiply (Some 2L) None

        Assert.That(Day05Part2.operate instruction 4096L, Is.EqualTo(8192L))

    [<Test>]
    member _.Example2() =
        let instruction = makeInstruction Day05Part1.Operation.Multiply (Some 2L) None

        Assert.That(Day05Part2.operate instruction 8192L, Is.EqualTo(8192L))

    [<Test>]
    member _.MaxUnderThreshold() =
        let instruction = makeInstruction Day05Part1.Operation.Backspace None None

        Assert.That(Day05Part2.operate instruction 99999L, Is.EqualTo(9999L))

    [<Test>]
    member _.FirstOverThreshold() =
        let instruction = makeInstruction Day05Part1.Operation.Multiply (Some 10L) None

        Assert.That(Day05Part2.operate instruction 1000L, Is.EqualTo(1000L))


