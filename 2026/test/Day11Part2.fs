namespace _2026.Tests

open AoC
open System
open NUnit.Framework
open _2026

[<TestFixture>]
type Day11Part2 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 11 testNumber

    let unconditionalAdd: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = true
          Day11Part2.x = 10L
          Day11Part2.greaterThan = Int64.MinValue
          Day11Part2.lessThan = Int64.MaxValue }

    let unconditionalSubFrom: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = false
          Day11Part2.x = 100L
          Day11Part2.greaterThan = Int64.MinValue
          Day11Part2.lessThan = Int64.MaxValue }

    let greaterThanAdd: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = true
          Day11Part2.x = 5L
          Day11Part2.greaterThan = 20L // runs when acc > 20 (i.e. acc >= 21)
          Day11Part2.lessThan = Int64.MaxValue }

    let greaterThanSubFrom: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = false
          Day11Part2.x = 100L
          Day11Part2.greaterThan = 50L // runs when acc > 50 (i.e. acc >= 51)
          Day11Part2.lessThan = Int64.MaxValue }

    let lessThanAdd: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = true
          Day11Part2.x = 10L
          Day11Part2.greaterThan = Int64.MinValue
          Day11Part2.lessThan = 20L // runs when acc < 20 (i.e. acc <= 19)
        }

    let lessThanSubFrom: Day11Part2.InstructionSet =
        { Day11Part2.isAddTo = false
          Day11Part2.x = 100L
          Day11Part2.greaterThan = Int64.MinValue
          Day11Part2.lessThan = 30L // runs when acc < 30 (i.e. acc <= 29)
        }

    [<Test>]
    member _.Example1() =
        Assert.That(Day11Part2.run(getInput 1), Is.EqualTo(40))

    [<Test>]
    member _.``Unconditional add subtracts x from range endpoints``() =
        let actual = Day11Part2.unprocessInstruction (20L, 30L) unconditionalAdd
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (10L, 20L) |]))

    [<Test>]
    member _.``Unconditional sub-from reflects across X and flips endpoints``() =
        let actual = Day11Part2.unprocessInstruction (20L, 30L) unconditionalSubFrom
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (70L, 80L) |]))

    [<Test>]
    member _.``Greater-than add when both true and false branches apply``() =
        let actual = Day11Part2.unprocessInstruction (15L, 30L) greaterThanAdd
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (21L, 25L); (15L, 20L) |]))

    [<Test>]
    member _.``Greater-than add when only false branch matches``() =
        let actual = Day11Part2.unprocessInstruction (0L, 10L) greaterThanAdd
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (0L, 10L) |]))

    [<Test>]
    member _.``Greater-than sub-from handles reversed inverted bounds``() =
        let actual = Day11Part2.unprocessInstruction (35L, 60L) greaterThanSubFrom
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (51L, 65L); (35L, 50L) |]))

    [<Test>]
    member _.``Less-than add when both true and false branches apply``() =
        let actual = Day11Part2.unprocessInstruction (15L, 25L) lessThanAdd
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (5L, 15L); (20L, 25L) |]))

    [<Test>]
    member _.``Less-than sub-from when both branches are in range``() =
        let actual = Day11Part2.unprocessInstruction (80L, 90L) lessThanSubFrom
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (10L, 20L); (80L, 90L) |]))

    [<Test>]
    member _.``Single-point range works identically to interval``() =
        let actual = Day11Part2.unprocessInstruction (42L, 42L) unconditionalAdd
        Assert.That(actual, Is.EqualTo<(int64 * int64) array>([| (32L, 32L) |]))

module Day11Part2RoundTripHelpers =

    let toPart1Instruction (inst: Day11Part2.InstructionSet) : Day11Part1.InstructionSet =
        { Day11Part1.isAddTo = inst.isAddTo
          Day11Part1.x = inst.x
          Day11Part1.greaterThan = inst.greaterThan
          Day11Part1.lessThan = inst.lessThan }

    let expandRanges (ranges: (int64 * int64) array) : Set<int64> =
        ranges
        |> Array.collect (fun (a, b) -> [| a .. b |])
        |> Set.ofArray

    let assertRoundTrip (preStart: int64) (preEnd: int64) (inst: Day11Part2.InstructionSet) =
        let preInputs = [| preStart .. preEnd |]
        let part1Inst = toPart1Instruction inst

        let postRanges =
            preInputs
            |> Array.map (fun acc -> Day11Part1.processInstruction acc part1Inst)
            |> Array.map (fun v -> (v, v))
            |> Day11Part2.dedupeRanges

        let recoveredRanges =
            postRanges
            |> Array.collect (fun r -> Day11Part2.unprocessInstruction r inst)
            |> Day11Part2.dedupeRanges

        let expectedSet = Set.ofArray preInputs
        let recoveredSet = expandRanges recoveredRanges

        Assert.That(recoveredSet, Is.SupersetOf(expectedSet))
        Assert.That(recoveredRanges, Is.EqualTo<(int64 * int64) array>([| (preStart, preEnd) |]))

    let assertSequenceRoundTrip
        (preStart: int64)
        (preEnd: int64)
        (instructions: Day11Part2.InstructionSet list)
        =
        let preInputs = [| preStart .. preEnd |]
        let part1Instructions = instructions |> List.map toPart1Instruction

        let postRanges =
            preInputs
            |> Array.map (fun initialAcc ->
                part1Instructions
                |> List.fold Day11Part1.processInstruction initialAcc)
            |> Array.map (fun finalAcc -> (finalAcc, finalAcc))
            |> Day11Part2.dedupeRanges

        let recoveredRanges =
            instructions
            |> List.rev
            |> List.fold Day11Part2.unprocessInstructions postRanges

        let expectedSet = Set.ofArray preInputs
        let recoveredSet = expandRanges recoveredRanges

        Assert.That(Set.isSubset expectedSet recoveredSet, Is.True)

[<TestFixture>]
type Day11Part2RoundTripTests () =

    [<Test>]
    member _.``Unconditional add recovers pre-step range``() =
        let inst: Day11Part2.InstructionSet =
            { Day11Part2.isAddTo = true
              Day11Part2.x = 12L
              Day11Part2.greaterThan = Int64.MinValue
              Day11Part2.lessThan = Int64.MaxValue }

        Day11Part2RoundTripHelpers.assertRoundTrip -10L 15L inst

    [<Test>]
    member _.``Unconditional sub-from recovers pre-step range``() =
        let inst: Day11Part2.InstructionSet =
            { Day11Part2.isAddTo = false
              Day11Part2.x = 100L
              Day11Part2.greaterThan = Int64.MinValue
              Day11Part2.lessThan = Int64.MaxValue }

        Day11Part2RoundTripHelpers.assertRoundTrip 10L 30L inst

    [<Test>]
    member _.``Greater-than guard with non-overlapping branches recovers range``() =
        let inst: Day11Part2.InstructionSet =
            { Day11Part2.isAddTo = true
              Day11Part2.x = 50L
              Day11Part2.greaterThan = 20L
              Day11Part2.lessThan = Int64.MaxValue }

        Day11Part2RoundTripHelpers.assertRoundTrip -10L 30L inst

    [<Test>]
    member _.``Less-than guard with sub-from recovers range``() =
        let inst: Day11Part2.InstructionSet =
            { Day11Part2.isAddTo = false
              Day11Part2.x = 100L
              Day11Part2.greaterThan = Int64.MinValue
              Day11Part2.lessThan = 15L }

        Day11Part2RoundTripHelpers.assertRoundTrip 20L 40L inst

[<TestFixture>]
type Day11Part2SequenceTests () =

    [<Test>]
    member _.``Multi-step sequence with guards and add/sub-from recovers superset of pre-image``() =
        let program: Day11Part2.InstructionSet list =
            [ { Day11Part2.isAddTo = true
                Day11Part2.x = 100L
                Day11Part2.greaterThan = 5L
                Day11Part2.lessThan = Int64.MaxValue }
              { Day11Part2.isAddTo = true
                Day11Part2.x = 10L
                Day11Part2.greaterThan = Int64.MinValue
                Day11Part2.lessThan = Int64.MaxValue }
              { Day11Part2.isAddTo = false
                Day11Part2.x = 200L
                Day11Part2.greaterThan = Int64.MinValue
                Day11Part2.lessThan = 50L } ]

        Day11Part2RoundTripHelpers.assertSequenceRoundTrip -10L 10L program

    [<Test>]
    member _.``Reverse fold handles empty instruction list as identity``() =
        let recovered =
            []
            |> List.rev
            |> List.fold Day11Part2.unprocessInstructions [| (5L, 12L) |]

        Assert.That(recovered, Is.EqualTo<(int64 * int64) array>([| (5L, 12L) |]))