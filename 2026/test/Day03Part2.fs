namespace _2026.Tests

open AoC
open NUnit.Framework
open _2026

[<TestFixture>]
type Day03Part2 () =

    let getInput testNumber =
        AoC.Input.getTestInput 2026 3 testNumber

    [<Test>]
    member _.Example1() =
        Assert.That(Day03Part2.run(getInput 21), Is.EqualTo(1))

    [<Test>]
    member _.Example2() =
        Assert.That(Day03Part2.run(getInput 22), Is.EqualTo(1))
    
    [<Test>]
    member _.Example3() =
        Assert.That(Day03Part2.run(getInput 23), Is.EqualTo(1))
        
    [<Test>]
    member _.Example4() =
        Assert.That(Day03Part2.run(getInput 24), Is.EqualTo(1))

    [<Test>]
    member _.Example5() =
        Assert.That(Day03Part2.run(getInput 25), Is.EqualTo(6))

    [<Test>]
    member _.Example6() =
        Assert.That(Day03Part2.run(getInput 26), Is.EqualTo(6))
    
    [<Test>]
    member _.Example7() =
        Assert.That(Day03Part2.run(getInput 27), Is.EqualTo(5))
        
    [<Test>]
    member _.Example8() =
        Assert.That(Day03Part2.run(getInput 28), Is.EqualTo(196))
