open FSharp.Core
let romanToArabic = function
    | "I" -> 1
    | "V" -> 5
    | "X" -> 10
    | _ -> 0

let sumRomanNumbers (seq : Seq<string>) =
    seq
    |> Seq.fold (fun acc x -> acc + romanToArabic x) 0

let romanNumbers = Seq.init 9 (fun i -> string (i + 1)) |> Seq.map (fun i -> sprintf "%A" i)

let sum = sumRomanNumbers romanNumbers

printfn "Сумма римских чисел: %d" sum