//open System

////let N = 115.375
//printf "Введите длину в дюймах"
//let N = float(Console.ReadLine())
//let d =2.54

//let M x : int =
//    int(x * d)/100

//let SM x : int =
//    int(x * d) - (M x) * 100

//let MM x : float =
//    ((x* d) - float(M x) * 100. - float(SM x)) * 10.

//printf " %f дм = %i м и %i см %f мм " N (M N) (SM N) (MM N)








open System
let checkstr(x:string)=
    match(Int32.TryParse(x)) with
    |(true,value)->(int32(value))
    |_-> -1
let checkstr2(x:string)=
    match(Int32.TryParse(x)) with
    |(false,value)->(float32(value))
    |_-> ignore (1)

let main =
    printfn "Сколько элементов в списке:"
    let n = Console.ReadLine()
    let n2=checkstr(n)
    let i = 1
    if n2 <> -1 then
        printfn "Введите элементы списка:"
        for i=1 to n2 do
        let x = Console.ReadLine()
        let x2 = checkstr2(x)
        if x2 <> -1.0 then
            let a = [
                         if x2 % 2. = 0 then
                            yield 1
                         else
                            yield 0]

            printfn "%A" a
        else
            printfn "Ошибка"
    else
        printfn "Ошибка"

//let x = int(Console.ReadLine())
//let rec rec =
//let a = [
//        if x % 2 = 0 then
//            yield x
//        ]

//let rec p (acc : bigint) (value : bigint) =
//    if value = 0I
//    then acc
//    else p (acc * (value % 10I)) (value / 10I)
 
//let rec main unit = 
//        printf "Ввидте число "
//        System.Console.ReadLine()
//        |>(fun line -> bigint(System.Convert.ToInt32(line)))
//        |>p 1I
//        |>printfn "Произведение цифр в числе %A"
//        0