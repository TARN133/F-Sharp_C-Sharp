open System

let rec last  = function
    | d when d < 10 -> d
    | x -> last (x/10)

let n = (Console.ReadLine()).Split() |> Seq.map(int) |> Seq.toList
let x = List.map last n

printfn "%A" x 

