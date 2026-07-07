using Banco;
using Xunit;

namespace Banco.Tests
{
    public class ContaBancariaTest
    {
        [Fact(DisplayName = "Criar uma conta e testar o titular e saldo")]
        public void Construtor_CriarTitularValido_CriarContaComSaldoInicial(){

            //Arrange e Act
            ContaBancaria conta = new ContaBancaria("Maria", 200);

            //Assert
            Assert.Equal("Maria", conta.Titular);
            Assert.Equal(200, conta.Saldo);
        }

        [Fact(DisplayName = "Aumentar saldo Inicial")]
        public void Depositar_ComValorPositivo_AumentarSaldo(){
            
            //Arrange 
            ContaBancaria conta = new ContaBancaria("Kauan", 100);

            //Act
            conta.Depositar(200);

            //Assert
            Assert.Equal("Kauan", conta.Titular);
            Assert.Equal(300, conta.Saldo);
        }

        [Fact(DisplayName = "Sacar saldo da conta")]
        public void Sacar_ComSaldoSuficiente_DiminuiSaldo(){

            //Arrange
            ContaBancaria conta = new ContaBancaria("Vitor", 200);
            //Act
            conta.Sacar(80);
            //Assert
            Assert.Equal(120, conta.Saldo);
        }

        [Fact(DisplayName = "Verificar se tem saldo suficiente")]
        public void TemSaldoSuficiente_ComSaldoSuficiente_Verdadeiro(){

            //Arrange
            ContaBancaria conta = new ContaBancaria("Josvaldo", 100);

            //Act
            bool temSaldoSuficiente = conta.TemSaldoSuficiente(50);

            //Assert
            Assert.True(temSaldoSuficiente);

        }

        [Theory(DisplayName = "Verificar difentes situações de saldo")]
        [InlineData(100, 100, true)] // Saldo igual ao valor -> Suficiente (true)
        [InlineData(100, 150, false)] // Valor maior que saldo -> Insuficiente(false)
        [InlineData(100, 50, true)] // Valor menor que o saldo -> Suficiente (true)
        public void TemSaldosuficiente_RetornaResultadoEsperado(decimal saldo, decimal valor, bool esperado){

            //Arrange
            ContaBancaria conta = new ContaBancaria("Lucia", saldo);

            //Act
            bool resultado = conta.TemSaldoSuficiente(valor);

            //Assert
            Assert.Equal(esperado, resultado);

        }

        [Fact(DisplayName = "Erro de saldo insuficiente")]
        public void Sacar_ComSaldoInsuficiente_LancaInvalidOperationException(){
            //Arrange
            ContaBancaria conta = new ContaBancaria("Carlos", 50);

            //Act
            var excecao = Assert.Throws<InvalidOperationException>(() => conta.Sacar(100));

            //Assert
            Assert.Equal("Saldo Insuficiente", excecao.Message);

        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]

        public void Depositar_ComValorInvalido_LancaArgumentException( decimal valor){

            //Arrange
            ContaBancaria conta = new ContaBancaria("Pedro", 100);

            //Act e Assert
            Assert.Throws<ArgumentException>(() => conta.Depositar(valor));

        }
        
    }
}
