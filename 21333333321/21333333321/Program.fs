open System


//// "fafafa".Length;;

//let rec f () = 
//    let line = Console.ReadLine()
//    match line with
//        | "" -> 0
//        | _ -> f () + 1

//printfn "%A" (f ())

let x = List.sumBy(fun x ->  x) [1;2;3;4]
let x1 = List.sum [1;-2;3;-4]
printf "%A:%d" x x1