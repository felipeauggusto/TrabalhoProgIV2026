using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Models;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPedidoCommand : AbstractCommand
    {
        public override bool CanExecute(object? parameter)
        {
            var viewModel = parameter as ListarProdutosViewModel;

            return viewModel is not null && viewModel.Pedido.Produtos.Any();
        }

        public override void Execute(object? parameter)
        {
            var viewModel = parameter as ListarProdutosViewModel;

            //para o usuário final em teoria não importa esse teste
            //mas é fundamental para garantir a qualidade de código a longo prazo
            if (viewModel is null)
            {
                MessageBox.Show("Parâmetro obrigatório não informado! Verifique.");
                return;
            }

            ucReceberPedido.Exibir(viewModel.MainWindow, viewModel.Pedido);
        }
    }
}
