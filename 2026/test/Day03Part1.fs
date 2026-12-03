namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day03Part1 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 3 testNumber

    [<Test>]
    member _.Example01() =
        Assert.That(Day03Part1.run(getInput 1), Is.EqualTo(1))

    [<Test>]
    member _.Example02() =
        Assert.That(Day03Part1.run(getInput 2), Is.EqualTo(1))
    
    [<Test>]
    member _.Example03() =
        Assert.That(Day03Part1.run(getInput 3), Is.EqualTo(1))
        
    [<Test>]
    member _.Example04() =
        Assert.That(Day03Part1.run(getInput 4), Is.EqualTo(1))

    [<Test>]
    member _.Example05() =
        Assert.That(Day03Part1.run(getInput 5), Is.EqualTo(2))

    [<Test>]
    member _.Example06() =
        Assert.That(Day03Part1.run(getInput 6), Is.EqualTo(2))
    
    [<Test>]
    member _.Example07() =
        Assert.That(Day03Part1.run(getInput 7), Is.EqualTo(2))
        
    [<Test>]
    member _.Example08() =
        Assert.That(Day03Part1.run(getInput 8), Is.EqualTo(2))

    [<Test>]
    member _.Example09() =
        Assert.That(Day03Part1.run(getInput 9), Is.EqualTo(5))

    [<Test>]
    member _.Example10() =
        Assert.That(Day03Part1.run(getInput 10), Is.EqualTo(30))
    