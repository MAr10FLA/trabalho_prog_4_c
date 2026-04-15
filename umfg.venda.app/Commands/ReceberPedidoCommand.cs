using System;
using System.Linq;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;
using umfg.venda.app.UserControls;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPedidoCommand : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            // 📌 ViewModel da tela de produtos
            var vm = parameter as ListarProdutosViewModel;

            // 🔴 validação de segurança
            if (vm == null)
            {
                MessageBox.Show("Erro interno: ViewModel inválido.");
                return;
            }

            // 🔴 valida se existe pedido e produtos
            if (vm.Pedido == null || vm.Pedido.Produtos == null || !vm.Pedido.Produtos.Any())
            {
                MessageBox.Show("Adicione produtos antes de ir para o pagamento.");
                return;
            }

            // 🟢 ABRE TELA DE PAGAMENTO (SEU PADRÃO CORRETO)
            ucReceberPedido.Exibir(vm.MainWindow, vm.Pedido);
        }
        private bool ValidarCartaoLuhn(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                return false;

            int soma = 0;
            bool alternar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(numero[i]))
                    return false;

                int n = numero[i] - '0';

                if (alternar)
                {
                    n *= 2;
                    if (n > 9)
                        n -= 9;
                }

                soma += n;
                alternar = !alternar;
            }

            return soma % 10 == 0;
        }
    }
}