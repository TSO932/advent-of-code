namespace _2026

open System

module Day05Part1 =

    type Operation =
        | Append = 0
        | Multiply = 1
        | Divide = 2
        | Substitute = 3
        | Octal = 4
        | Backspace = 5

    type Instruction = {
        operation: Operation
        a: int64 option
        b: int64 option
        }

    let getInstuction (input: string) : Instruction =
        let instruction operation a b = {
            operation = operation
            a = a
            b = b
        }

        match input[1] with
        | 'o' -> instruction Operation.Octal None None
        | 'b' -> instruction Operation.Backspace None None
        | '*' ->
            let a = input[2 .. input.Length - 2] |> int64
            instruction Operation.Multiply (Some a) None
        | '/' ->
            let a = input[2 .. input.Length - 2] |> int64
            instruction Operation.Divide (Some a) None
        | _ ->
            let separator = input.IndexOf("->", StringComparison.Ordinal)

            if separator >= 0 then
                let a = int64 input[1 .. separator - 1]
                let b = int64 input[separator + 2 .. input.Length - 2]
                instruction Operation.Substitute (Some a) (Some b)
            else
                let a = int64 input[1 .. input.Length - 2]
                instruction Operation.Append (Some a) None

    let append (a: int64) (x: int64) : int64 =
        if a < 0L || a > 9L then
            invalidArg "a" $"Only expected a single digit, positive integer. Actual value = {a}"
        else
            x * 10L + a

    let bksp (x: int64) : int64 = x / 10L

    let multiply (a: int64) (x: int64) : int64= x * a

    let divide (a: int64) (x: int64) : int64 = x / a
    
    let toOctal (x: int64) : int64 =
    
        if x = 0L then
            0L
        else
            let rec loop (value: int64) (place: int64) (acc: int64) =
                if value = 0L then acc
                else
                    let rem = value % 8L
                    loop (value / 8L) (place * 10L) (acc + rem * place)

            loop x 1L 0L

    let substitute (a: int64) (b: int64) (x: int64) : int64 =
        (string x).Replace(string a, string b)
        |> int64

    let operate (instruction: Instruction) (x: int64) : int64 =

        let a =
            match instruction.a with
            | Some a -> a
            | None -> 0

        let b =
            match instruction.b with
            | Some b -> b
            | None -> 0

        match instruction.operation with
        | Operation.Append -> append a x
        | Operation.Multiply -> multiply a x
        | Operation.Divide -> divide a x
        | Operation.Substitute -> substitute a b x
        | Operation.Octal -> toOctal x
        | _ -> bksp x

    let operateSet (instructions:seq<Instruction>) (values:seq<int64>) : seq<int64> =
        instructions
        |> Seq.map (fun inst -> values |> Seq.map (fun v -> operate inst v))
        |> Seq.concat
        |> Seq.distinct

    let pressButtons (presses: int64) (instructions: seq<Instruction>) : int64 =

        let rec loop (numbers: seq<int64>, presses:int64) =
            if presses = 0 then
                Seq.sum numbers
            else
                loop (operateSet instructions numbers, presses - 1L)

        loop ([| 0L |], presses)

    let parseInput (input: string) =

       input.Split(' ')
       |> Seq.map getInstuction

    let run (input: string) =
        input
        |> parseInput
        |> pressButtons 3L
