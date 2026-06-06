using System;

public class Lapis
{
	public string cor;
	public int tamanho;

    public Lapis(string cor, int tamanho) {

		this.cor = cor;
		this.tamanho = tamanho;

	}

    public void Escrever(string texto)
    {
        Console.WriteLine("Escrevendo: " + texto);
    }
}
