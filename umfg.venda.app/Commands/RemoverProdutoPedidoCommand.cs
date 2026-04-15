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
    internal sealed class RemoverProdutoPedidoCommand : AbstractCommand
    {
        public override bool CanExecute(object? parameter)
        {
            var viewModel = parameter as ListarProdutosViewModel;

            return viewModel is not null && viewModel.Pedido.Produtos.Any();
        }

        public override void Execute(object? parameter)
        {
            var viewModel = parameter as ListarProdutosViewModel;

            if (viewModel is null)
            {
                MessageBox.Show("Parâmetro obrigatório não informado! Verifique.");
                return;
            }

            if (viewModel.ProdutoSelecionado is null || Guid.Empty.Equals(viewModel.ProdutoSelecionado.Id))
            {
                MessageBox.Show("Nenhum produto selecionado para remover do carrinho!");
                return;
            }

            //testa se o item selecionado pelo usuário consta na lista de itens do pedido
            //utilizando a passagem instrução lambda no método Any()
            if (!viewModel.Pedido.Produtos.Any(x => x.Id == viewModel.ProdutoSelecionado.Id))
            {
                MessageBox.Show($"{viewModel.ProdutoSelecionado.Descricao} não foi encontrado no carrinho!");
                return;
            }

            var confirmacao = MessageBox
                .Show("Deseja realmente remover este item no carrinho?",
                            "Confirmar produto", MessageBoxButton.YesNo);

            if (!MessageBoxResult.Yes.Equals(confirmacao))
            {
                return;
            }

            viewModel.Pedido.Produtos.Remove(viewModel.ProdutoSelecionado);
            viewModel.Pedido.Total = viewModel.Pedido.Produtos.Sum(x => x.Valor);
            viewModel.RaiseCanExecuteChanged();
        }
    }
}
