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
    internal sealed class ReceberCompraCommand : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            var viewModel = parameter as ReceberPedidoViewModel;

            if (viewModel == null)
            {
                MessageBox.Show("Parâmetro obrigatório não foi informado");
                return;
            }

            if (viewModel.CartaoSelecionado == TipoCartao.NaoSelecionado)
            {
                MessageBox.Show("Cartão não escolhido, verificar!");
                return;
            }

            if (!validaCartao(viewModel.NumeroCartao))
            {
                MessageBox.Show("Número de cartão inválido, tente novamente");
                return;
            }

            if (viewModel?.CVV is null || viewModel.CVV.ToString().Length != 3)
            {
                MessageBox.Show("Número de CVV inválido, tente novamente");
                return;
            }

            if (viewModel?.DataValidade is null || (viewModel.DataValidade.Year < DateTime.Now.Year) || (viewModel.DataValidade.Month < DateTime.Now.Month && viewModel.DataValidade.Year == DateTime.Now.Year))
            {
                MessageBox.Show("Data de validade inválida, tente novamente");
                return;
            }

            if (viewModel?.NomeCartao is null)
            {
                MessageBox.Show("Nome do cartão inválido, tente novamente");
                return;
            }

            viewModel.IsPedidoRecebido = true;
            viewModel.Notify();
        }

        public bool validaCartao(string numeroCartao)
        {
            var cartaoSemMascara = numeroCartao.Replace(" ", "").Replace("-", "");
            var digitoAtual = 0;
            var somaTotal = 0;
            var deveMultiplicar = false;

            for (var i = cartaoSemMascara.Length - 1; i >= 0; i--)
            {
                digitoAtual = cartaoSemMascara[i] - '0';

                if (deveMultiplicar)
                {
                    if (digitoAtual * 2 > 9)
                    {
                        var valorReduzido = digitoAtual * 2 - 9;
                        somaTotal += valorReduzido;
                    }
                    else
                    {
                        somaTotal += digitoAtual * 2;
                    }
                }
                else
                {
                    somaTotal += digitoAtual;
                }

                deveMultiplicar = !deveMultiplicar;
            }

            return somaTotal % 10 == 0;
        }
    }
}
