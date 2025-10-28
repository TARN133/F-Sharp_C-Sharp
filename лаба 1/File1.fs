open System

//let N = 115.375
printf "Введите длину в дюймах"
let N = float(Console.ReadLine())
let d =2.54

let M x : int =
    int(x * d)/100

let SM x : int =
    int(x * d) - (M x) * 100

let MM x : float =
    ((x* d) - float(M x) * 100. - float(SM x)) * 10.

printf " %f дм = %i м и %i см %f мм " N (M N) (SM N) (MM N)
