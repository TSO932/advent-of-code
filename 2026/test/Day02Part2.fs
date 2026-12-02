namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day02Part2 () =

    [<Test>]
    member _.Example0() =
        Assert.That(Day02Part2.run("rybryb"), Is.EqualTo(32))

    [<Test>]
    member _.Example1() =
        Assert.That(Day02Part2.run("vrvbvg"), Is.EqualTo(33))
    
    [<Test>]
    member _.Example2() =
        Assert.That(Day02Part2.run("groovyyoyo"), Is.EqualTo(55))
        
    [<Test>]
    member _.Example3() =
        Assert.That(Day02Part2.run("roygbvroygbvroygbv"), Is.EqualTo(103))