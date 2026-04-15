using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class AdicionarProdutoPedidoCommand : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            //'parameter' é convertido para o tipo 'ListarProdutosViewModel' usando a expressão 'as'
            var viewModel = parameter as ListarProdutosViewModel;

            //implementado Fail First (clean code)
            if (viewModel is null)
            {
                MessageBox.Show("Parâmetro obrigatório não foi informado");
                return;
            }

            if (viewModel.Pedido is null || Guid.Empty.Equals(viewModel.Pedido.Id))
            {
                MessageBox.Show("Pedido não foi criado corretamente! Verifique.");
                return;
            }

            if (viewModel.ProdutoSelecionado is null || Guid.Empty.Equals(viewModel.ProdutoSelecionado.Id))
            {
                MessageBox.Show("Nenhum produto selecionado! Verifique.");
                return;
            }

            var confirmacao = MessageBox
                .Show("Deseja realmente incluir este item no carrinho?",
                            "Confirmar produto", MessageBoxButton.YesNo);

            if (!MessageBoxResult.Yes.Equals(confirmacao))
            {
                return;
            }

            viewModel.Pedido.Produtos.Add(viewModel.ProdutoSelecionado); //adicionar o produto selecionado no pedido
            viewModel.Pedido.Total = viewModel.Pedido.Produtos.Sum(x => x.Valor); //atualizar o sub-total do pedido
            viewModel.RaiseCanExecuteChanged();
        }
    }
}
