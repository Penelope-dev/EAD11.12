using System;
using System.Collections.Generic;

namespace ead_11._12

{
    class Program
    {
        static void Main(string[] args)
        {
            List<Materia> materias = new List<Materia>
{
    new Materia("Portugues"),
    new Materia("Matematica"),
    new Materia("Geografia"),
    new Materia("Historia"),
    new Materia("Fisica"),
};

            double melhorNota = -1;
            List<string> melhoresMaterias = null;

            foreach (var m in materias)
            {
                Console.Write($"Digite a nota da materia {m.Nome}: ");
                double nota = double.Parse(Console.ReadLine());


                switch (m.Nome)
                {
                    case "Portugues":
                    case "Matematica":
                    case "Geografia":
                    case "Historia":
                    case "Fisica":
                        m.Nota = nota;

                        if (nota > melhorNota)
                        {
                            melhorNota = nota;
                            melhoresMaterias = new List<string> { m.Nome };
                        }
                        else if (nota == melhorNota)
                        {
                            melhoresMaterias.Add(m.Nome);
                        }
                        break;

                    default:
                        Console.WriteLine("Sem essa materia!");
                        break;
                }
            }

            Console.WriteLine("Materias com melhor nota:");
            foreach (var name in melhoresMaterias)
            {
                Console.WriteLine($"{name} | Nota: {melhorNota}");
            }
        }
    }
}

