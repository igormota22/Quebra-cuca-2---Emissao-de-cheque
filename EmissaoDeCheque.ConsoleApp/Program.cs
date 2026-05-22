

class Program
{
    static void Main()
    {
        string[] unidade = new string[20] {
            "", "Um", "Dois", "Três", "Quatro", "Cinco", "Seis", "Sete", "Oito", "Nove",
            "Dez", "Onze", "Doze", "Treze", "Quatorze", "Quinze", "Dezesseis", "Dezessete", "Dezoito", "Dezenove"
        };

        string[] dezena = {
            "", "", "Vinte", "Trinta", "Quarenta", "Cinquenta",
            "Sessenta", "Setenta", "Oitenta", "Noventa"
        };

        string[] centena = {
            "", "Cento", "Duzentos", "Trezentos", "Quatrocentos", "Quinhentos",
            "Seiscentos", "Setecentos", "Oitocentos", "Novecentos"
        };

        decimal valor = 8634560.90m;
        long reais = (long)valor;
        int centavos = (int)((valor - reais) * 100 + 0.001m);

        string valorExpressoReais = "";
        string valorExpressoCentavos = "";
        string moedaReal = reais == 1 ? "Real" : "Reais";
        string moedaCentavo = centavos == 1 ? "Centavo" : "Centavos";

        if (reais == 0)
        {
            valorExpressoReais = "Zero";
        }
        else
        {
            int milhoes = (int)(reais / 1000000);
            int milhares = (int)(reais % 1000000 / 1000);
            int centenas = (int)(reais % 1000);


            if (milhoes > 0)
            {
                int centenaPosicao = milhoes / 100;
                int resto = milhoes % 100;

                if (centenaPosicao == 1 && resto == 0)
                {
                    valorExpressoReais += "Cem";
                }
                else
                {
                    for (int indice = 0; indice < centena.Length; indice++)
                    {
                        if (indice == centenaPosicao) { valorExpressoReais += centena[indice]; break; }
                    }
                }

                if (resto > 0)
                {
                    if (centenaPosicao > 0) { valorExpressoReais += " e "; }

                    if (resto < 20)
                    {
                        for (int indice = 0; indice < unidade.Length; indice++)
                        {
                            if (indice == resto) { valorExpressoReais += unidade[indice]; break; }
                        }
                    }
                    else
                    {
                        int dezenaPosicao = resto / 10;
                        int unidadePosicao = resto % 10;
                        for (int indice = 0; indice < dezena.Length; indice++)
                        {
                            if (indice == dezenaPosicao) { valorExpressoReais += dezena[indice]; break; }
                        }
                        if (unidadePosicao > 0)
                        {
                            valorExpressoReais += " e ";
                            for (int indice = 0; indice < unidade.Length; indice++)
                            {
                                if (indice == unidadePosicao) { valorExpressoReais += unidade[indice]; break; }
                            }
                        }
                    }
                }
                valorExpressoReais += milhoes == 1 ? " Milhão" : " Milhões";
            }


            if (milhares > 0)
            {
                if (valorExpressoReais != "") { valorExpressoReais += " "; }

                if (milhares == 1)
                {
                    valorExpressoReais += "Mil";
                }
                else
                {
                    int centenaPosicao = milhares / 100;
                    int resto = milhares % 100;

                    if (centenaPosicao == 1 && resto == 0)
                    {
                        valorExpressoReais += "Cem";
                    }
                    else
                    {
                        for (int indice = 0; indice < centena.Length; indice++)
                        {
                            if (indice == centenaPosicao) { valorExpressoReais += centena[indice]; break; }
                        }
                    }

                    if (resto > 0)
                    {
                        if (centenaPosicao > 0) { valorExpressoReais += " e "; }

                        if (resto < 20)
                        {
                            for (int indice = 0; indice < unidade.Length; indice++)
                            {
                                if (indice == resto) { valorExpressoReais += unidade[indice]; break; }
                            }
                        }
                        else
                        {
                            int dezenaPosicao = resto / 10;
                            int unidadePosicao = resto % 10;
                            for (int indice = 0; indice < dezena.Length; indice++)
                            {
                                if (indice == dezenaPosicao) { valorExpressoReais += dezena[indice]; break; }
                            }
                            if (unidadePosicao > 0)
                            {
                                valorExpressoReais += " e ";
                                for (int indice = 0; indice < unidade.Length; indice++)
                                {
                                    if (indice == unidadePosicao) { valorExpressoReais += unidade[indice]; break; }
                                }
                            }
                        }
                    }
                    valorExpressoReais += " Mil";
                }
            }

            if (centenas > 0)
            {
                if (valorExpressoReais != "")
                {
                    if (centenas < 100 || centenas % 100 == 0) { valorExpressoReais += " e "; }
                    else { valorExpressoReais += " "; }
                }

                int centenaPosicao = centenas / 100;
                int resto = centenas % 100;

                if (centenaPosicao == 1 && resto == 0)
                {
                    valorExpressoReais += "Cem";
                }
                else
                {
                    for (int indice = 0; indice < centena.Length; indice++)
                    {
                        if (indice == centenaPosicao) { valorExpressoReais += centena[indice]; break; }
                    }
                }

                if (resto > 0)
                {
                    if (centenaPosicao > 0) { valorExpressoReais += " e "; }

                    if (resto < 20)
                    {
                        for (int indice = 0; indice < unidade.Length; indice++)
                        {
                            if (indice == resto) { valorExpressoReais += unidade[indice]; break; }
                        }
                    }
                    else
                    {
                        int dezenaPosicao = resto / 10;
                        int unidadePosicao = resto % 10;
                        for (int indice = 0; indice < dezena.Length; indice++)
                        {
                            if (indice == dezenaPosicao) { valorExpressoReais += dezena[indice]; break; }
                        }
                        if (unidadePosicao > 0)
                        {
                            valorExpressoReais += " e ";
                            for (int indice = 0; indice < unidade.Length; indice++)
                            {
                                if (indice == unidadePosicao) { valorExpressoReais += unidade[indice]; break; }
                            }
                        }
                    }
                }
            }
        }

        if (centavos > 0)
        {
            if (centavos < 20)
            {
                for (int indice = 0; indice < unidade.Length; indice++)
                {
                    if (indice == centavos) { valorExpressoCentavos = unidade[indice]; break; }
                }
            }
            else
            {
                int dezenaPosicao = centavos / 10;
                int unidadePosicao = centavos % 10;
                for (int indice = 0; indice < dezena.Length; indice++)
                {
                    if (indice == dezenaPosicao) { valorExpressoCentavos = dezena[indice]; break; }
                }
                if (unidadePosicao > 0)
                {
                    valorExpressoCentavos += " e ";
                    for (int indice = 0; indice < unidade.Length; indice++)
                    {
                        if (indice == unidadePosicao) { valorExpressoCentavos += unidade[indice]; break; }
                    }
                }
            }
        }

        if (reais > 0 && centavos > 0)
            Console.WriteLine($"{valorExpressoReais} {moedaReal} e {valorExpressoCentavos} {moedaCentavo}");
        else if (reais > 0)
            Console.WriteLine($"{valorExpressoReais} {moedaReal}");
        else if (centavos > 0)
            Console.WriteLine($"{valorExpressoCentavos} {moedaCentavo}");
    }
}