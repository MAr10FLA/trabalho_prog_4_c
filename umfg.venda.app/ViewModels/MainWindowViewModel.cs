using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;

namespace umfg.venda.app.ViewModels
{
    internal sealed class MainWindowViewModel : AbstractViewModel, IObserver
    {
        private UserControl _userControl;

        public UserControl UserControl
        {
            get => _userControl;
            set => SetField(ref _userControl, value);
        }

        public ListarProdutosCommand ListarProdutos { get; private set; } = new();

        public MainWindowViewModel() : base("UMFG - Tela Pricipal")
        {
        }

        public void Update(ISubject subject)
        {
            if (subject is ListarProdutosViewModel listarVm)
            {
                UserControl = listarVm.UserControl;
            }

            if (subject is ReceberPedidoViewModel receberVm)
            {
                // 🔒 VALIDAÇÃO: só entra se tiver produtos no pedido
                if (receberVm.Pedido == null ||
                    receberVm.Pedido.Produtos == null ||
                    !receberVm.Pedido.Produtos.Any())
                {
                    MessageBox.Show("Adicione itens ao pedido antes de continuar.");
                    return;
                }

                UserControl = receberVm.UserControl;
            }
        }
    }
}