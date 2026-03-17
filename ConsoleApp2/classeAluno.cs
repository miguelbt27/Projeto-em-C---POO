// Projeto em C# com foco no aprendizado de Programação Orientada a Objetos (POO).
// Aborda conceitos como encapsulamento, uso de propriedades, construtores e validações.


using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    class Aluno
    {
        public double Nota
        {
            set { DefinirNota(value); }
            get { return nota; }
        }


        public int Idade
        {
            set { DefinirIdade(value); }
            get { return idade; }
        }
        public string nome;
        private int idade;
        private double nota;

        public void Exibindo()
        {
              Exibir1(); 
        }


        private void Exibir1()
        {
            Console.WriteLine($"O nome dele(a) é {nome}.");
            Console.WriteLine($"E a idade é {idade}.");
            Console.WriteLine($"A nota dele(a) é {nota}.");
        }


        public string Nome { private set; get; }    // Propriedae Nome pode
                                                    // ser atribuída (set) apenas
                                                    // dentro da classe.
                                                    // E pode ser lida (get) de 
                                                    // dentro e de fora.


        public Aluno()          // Construtor do objeto. Inicializa!
        {
            Console.WriteLine("Criando um novo objeto Aluno!");
            Console.WriteLine("Executando o CONSTRUTOR de Aluno.");
            Nome = "Fulano";    // Nome inicial de cada novo objeto.
            idade = 18;         // Idade inicial de cada novo objeto.
            nota = 3;           // Nota inicial de cada novo objeto.

        }


        public Aluno(string nomeAluno)    // Outro construtor!
        {
            Console.WriteLine($"Executando construtor com nome {nomeAluno}");
            Nome = nomeAluno;       // Define o valor inicial do atributo nome.
            idade = 14;
            nota = 5;
        }

       
        public Aluno(string nomeAluno, int idadeAluno)
        {
            Console.WriteLine(
                $"Construtor para aluno com nome {nomeAluno} e idade {idadeAluno}");
            Nome = nomeAluno;
            idade = idadeAluno;
            nota = 6.7;
        }






        public void DefinirNota(double NotaCerta)
        {
            if (NotaCerta >= 0 && NotaCerta <= 10)
            {
                nota = NotaCerta;
            }
            if (NotaCerta > 10)
            {
                nota = 10;
                Console.WriteLine("Sua nota foi automaticamente para 10.");
                Console.WriteLine("ESCREVA CERTO!!!");
            }
            else
            {
                nota = 0;
                Console.WriteLine("VOCE DIGITOU A NOTA ERRADA!!");



            }
        }

        public void DefinirIdade(int novaIdade)
        {
            if (novaIdade >= 0) // se idade valor valido
            {
                idade = novaIdade;
            }
            else
            {
                idade = 0;
                Console.WriteLine("ERRO! Proibida esse tipo de idade");
                Console.WriteLine("ERRO! DIGITE UM NUMERO VÀLIDO!");
            }
        }
        public void Exibir()
        {
            Console.WriteLine($"O nome dele(a) é {Nome}.");
            Console.WriteLine($"E a idade é {idade}.");
            Console.WriteLine($"A nota dele(a) é {Nota}.");
        }

    }
}