namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day01Part1 () =

    [<Test>]
    member _.Run() =

        let input = ["Mary"; "has"; "a"; "little"; "lamb."]

        Assert.That(Day01Part1.run(input), Is.EqualTo(0))
