namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day05Part1 () =

    let makeInstruction operation a b : Day05Part1.Instruction = {
        operation = operation
        a = a
        b = b
    }

    [<Test>]
    member _.Example() =
        let actual = Day05Part1.run "[9] [*9] [/2] [1->9] [oct] [bksp]"

        Assert.That(actual, Is.EqualTo(4268L))
        
    [<Test>]
    member _.parseInput() =
        let instruction operation a b : Day05Part1.Instruction = {
            operation = operation
            a = a
            b = b
        }

        let expected = [|
            instruction Day05Part1.Operation.Append (Some 9L) None
            instruction Day05Part1.Operation.Multiply (Some 9L) None
            instruction Day05Part1.Operation.Divide (Some 2L) None
            instruction Day05Part1.Operation.Substitute (Some 1L) (Some 9L)
            instruction Day05Part1.Operation.Octal None None
            instruction Day05Part1.Operation.Backspace None None
        |]

        let actual =
            Day05Part1.parseInput("[9] [*9] [/2] [1->9] [oct] [bksp]")
            |> Seq.toArray

        Assert.That(actual, Is.EqualTo(expected :> obj))

    [<Test>]
    member _.AppendNegativeDigitThrows() =
        Assert.Throws<System.ArgumentException>(fun () ->
            Day05Part1.append -1L 42L |> ignore)
        |> ignore

    [<Test>]
    member _.AppendZero() =
        Assert.That(Day05Part1.append 0L 42L, Is.EqualTo(420L))

    [<Test>]
    member _.AppendNine() =
        Assert.That(Day05Part1.append 9L 42L, Is.EqualTo(429L))

    [<Test>]
    member _.AppendTenThrows() =
        Assert.Throws<System.ArgumentException>(fun () ->
            Day05Part1.append 10L 42L |> ignore)
        |> ignore

    [<Test>]
    member _.BackspaceRemovesLastDigitFrom26() =
        Assert.That(Day05Part1.bksp 26L, Is.EqualTo(2L))

    [<Test>]
    member _.BackspaceRemovesLastDigitFrom2() =
        Assert.That(Day05Part1.bksp 2L, Is.EqualTo(0L))

    [<Test>]
    member _.MultiplyByElevenWhenDisplayIsZero() =
        Assert.That(Day05Part1.multiply 11L 0L, Is.EqualTo(0L))

    [<Test>]
    member _.Multiply123ByEleven() =
        Assert.That(Day05Part1.multiply 11L 123L, Is.EqualTo(1353L))

    [<Test>]
    member _.Divide118BySevenRoundsDown() =
        Assert.That(Day05Part1.divide 7L 118L, Is.EqualTo(16L))

    [<Test>]
    member _.Divide16BySevenRoundsDown() =
        Assert.That(Day05Part1.divide 7L 16L, Is.EqualTo(2L))

    [<Test>]
    member _.ToOctal123() =
        Assert.That(Day05Part1.toOctal 123L, Is.EqualTo(173L))

    [<Test>]
    member _.ToOctal173() =
        Assert.That(Day05Part1.toOctal 173L, Is.EqualTo(255L))

    [<Test>]
    member _.ToOctalZero() =
        Assert.That(Day05Part1.toOctal 0L, Is.EqualTo(0L))

    [<Test>]
    member _.SubstituteAllInstancesOfOne() =
        Assert.That(Day05Part1.substitute 1L 8L 101L, Is.EqualTo(808L))

    [<Test>]
    member _.SubstituteZeroWithEight() =
        Assert.That(Day05Part1.substitute 0L 8L 0L, Is.EqualTo(8L))

    [<Test>]
    member _.OperateDispatchesEachOperation() =
        let cases = [
            makeInstruction Day05Part1.Operation.Append (Some 9L) None, 123L, 1239L
            makeInstruction Day05Part1.Operation.Multiply (Some 11L) None, 123L, 1353L
            makeInstruction Day05Part1.Operation.Divide (Some 7L) None, 118L, 16L
            makeInstruction Day05Part1.Operation.Substitute (Some 1L) (Some 8L), 101L, 808L
            makeInstruction Day05Part1.Operation.Octal None None, 123L, 173L
            makeInstruction Day05Part1.Operation.Backspace None None, 26L, 2L
        ]

        for instruction, value, expected in cases do
            Assert.That(Day05Part1.operate instruction value, Is.EqualTo(expected))
