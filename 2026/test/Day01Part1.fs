namespace _2026.Tests

open NUnit.Framework
open _2026

[<TestFixture>]
type Day01Part1 () =

    [<Test>]
    member _.Run() =

        let input = [
            "57";
            "57";
            "55";
            "57";
            "76";
            "78";
            "57";
            "45";
            "43";
            "78";
            "43";
            "76";
            "43";
            "78";
            "57";
            "45";
            "57";
            "76";
            "43";
            "43";
            "76"]

        Assert.That(Day01Part1.run(input), Is.EqualTo(186276))
