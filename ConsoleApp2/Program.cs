// Projeto em C# com foco no aprendizado de Programação Orientada a Objetos (POO).
// Aborda conceitos como encapsulamento, uso de propriedades, construtores e validações.


using ConsoleApp6;


var a1 = new Aluno();


a1.nome = "Jhonny";
a1.Idade = 4;
a1.Nota = 67;
a1.Exibindo();

Console.WriteLine(a1.Nome);

var a2 = new Aluno();
a2.Exibir();
var a3 = new Aluno("Maria");
a3.Exibir();

var a4 = new Aluno("José", 30);
a4.Exibir();