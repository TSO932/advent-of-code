namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day02Part1 () =

    [<Test>]
    member _.Example0() =
        Assert.That(Day02Part1.run("obbvb"), Is.EqualTo(16))

    [<Test>]
    member _.Example1() =
        Assert.That(Day02Part1.run("roygbv"), Is.EqualTo(11))
    
    [<Test>]
    member _.Example2() =
        Assert.That(Day02Part1.run("vbgyor"), Is.EqualTo(30))
        
    [<Test>]
    member _.Example3() =
        Assert.That(Day02Part1.run("vvvvvv"), Is.EqualTo(35))