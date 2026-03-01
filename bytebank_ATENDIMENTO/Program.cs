using bytebank_ATENDIMENTO.bytebank.Atendimento;
using bytebank_GeradorChavePix;

Console.WriteLine("Boas Vindas ao ByteBank, Atendimento.");
new ByteBankAtendimento().AtendimentoCliente(); // Cria uma nova instância da classe 'ByteBankAtendimento' e chama o método 'AtendimentoCliente' para iniciar o atendimento ao cliente.

//Console.WriteLine(GeradorPix.GetChavePix());

//var listaDeChaves = GeradorPix.GetChavesPix(10);

//foreach (var chave in listaDeChaves)
//{
//    Console.WriteLine(chave);
//}