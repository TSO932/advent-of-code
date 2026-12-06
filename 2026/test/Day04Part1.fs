namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
[<Ignore("Not implemented yet")>]
type Day04Part1 () =

    [<Test>]
    member _.Example1() =
        Assert.That(Day04Part1.getLength("rgbrgbrgbr"), Is.EqualTo(3)) // "rgb"

    [<Test>]
    member _.Example2() =
        Assert.That(Day04Part1.getLength("?rv"), Is.EqualTo(2)) // "vr"
    
    [<Test>]
    member _.Example3() =
        Assert.That(Day04Part1.getLength("o??v???y"), Is.EqualTo(3)) // "ovyvo"

    [<Test>]
    member _.Example4() =
        Assert.That(Day04Part1.getLength("??bg?v??"), Is.EqualTo(4)) // e.g. "bvbg"

    [<Test>]
    member _.Example5() =
        Assert.That(Day04Part1.getLength("??b?????"), Is.EqualTo(1)) // "b"

    [<Test>]
    member _.Example6() =
        Assert.That(Day04Part1.getLength("???"), Is.EqualTo(1)) // e.g. "r"

