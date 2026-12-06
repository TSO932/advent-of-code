namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day04Part1 () =

    [<Test>]
    member _.Example1() =
        Assert.That(Day04Part1.getLength("rgbrgbrgbr"), Is.EqualTo(3)) // "rgb"

    [<Test>]
    member _.Example2() =
        Assert.That(Day04Part1.getLength("?rv"), Is.EqualTo(2)) // "vr"
    
    [<Test>]
    member _.Example3() =
        Assert.That(Day04Part1.getLength("o??v???y"), Is.EqualTo(5)) // "ovyvo"

    [<Test>]
    member _.Example4() =
        Assert.That(Day04Part1.getLength("??bg?v??"), Is.EqualTo(4)) // e.g. "bvbg"

    [<Test>]
    member _.Example5() =
        Assert.That(Day04Part1.getLength("??b?????"), Is.EqualTo(1)) // "b"

    [<Test>]
    member _.Example6() =
        Assert.That(Day04Part1.getLength("???"), Is.EqualTo(1)) // e.g. "r"

    [<Test>]
    member _.IsValid1() =
        Assert.That(Day04Part1.isValid("rgbrgbrgbr", "rgb"), Is.EqualTo(true))
    [<Test>]
    member _.IsValid2() =
        Assert.That(Day04Part1.isValid("?rv", "vr"), Is.EqualTo(true))
    
    [<Test>]
    member _.IsValid3() =
        Assert.That(Day04Part1.isValid("o??v???y", "ovyvo"), Is.EqualTo(true))

    [<Test>]
    member _.IsValid4() =
        Assert.That(Day04Part1.isValid("??bg?v??", "bvbg"), Is.EqualTo(true))

    [<Test>]
    member _.IsValid5() =
        Assert.That(Day04Part1.isValid("??b?????", "b"), Is.EqualTo(true))

    [<Test>]
    member _.IsValid6() =
        Assert.That(Day04Part1.isValid("???", "r"), Is.EqualTo(true))

    [<Test>]
    member _.IsValidFalse() =
        Assert.That(Day04Part1.isValid("xxxxxxxyx", "xxx"), Is.EqualTo(false))
        

