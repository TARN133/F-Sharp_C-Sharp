
//Задание 1
open System

let Chet n =
    if n % 2 = 0 then
        1
    else
        0

[<EntryPoint>]
let main SCHET =    
    printfn "Введите числа (для завершения введите 'ex'):"
    
    let mutable input = ""
    let mutable numbers = []
    
    while input <> "ex" do
        input <- Console.ReadLine()
        
        match Int32.TryParse(input) with
        | true, num ->
            let result = Chet num
            numbers <- result :: numbers
        | _ ->
            printfn "Некорректный ввод."
    
    printfn "Результат:"
    numbers |> List.iter (fun n -> printf "%d " n)
    0 

////Задание 2

//open System

//let rec evenDigitsList () =
//    printfn "Пожалуйста введите число:"
//    let input = System.Console.ReadLine()
//    match Int32.TryParse(input) with
//    | (true, number) ->
//        let rec getEvenDigits (n: int) =
//            match n with
//            | 0 -> []
//            | _ when (n % 10) % 2 = 0 -> (n % 10) :: getEvenDigits (n / 10)
//            | _ -> getEvenDigits (n / 10)
//        let result = getEvenDigits (abs number) |> List.rev
//        printfn "Чётнын цифры: %A" result
//    | _ -> printfn "Ошибка"


//evenDigitsList()


