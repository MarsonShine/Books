using chapter_3;

var deque = Deque<char>.Empty
    .PushLeft('U').PushRight('V').PushLeft('T').PushLeft('S')
    .PushLeft('R').PushRight('W').PushRight('X').PushRight('Y');
deque = deque.PushLeft('Q');
deque = deque.PushRight('Z');
deque = deque.PushLeft('P').PushLeft('O').PushLeft('N')
    .PushLeft('M').PushLeft('L').PushLeft('K').PushLeft('J')
    .PushLeft('I').PushLeft('H').PushLeft('G').PushLeft('F');
deque = deque.PushLeft('E');
Console.WriteLine(string.Concat(deque));
