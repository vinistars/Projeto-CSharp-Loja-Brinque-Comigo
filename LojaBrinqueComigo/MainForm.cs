/*
 * Criado por SharpDevelop.
 * Usuário: aluno
 * Data: 15/04/2025
 * Hora: 18:52
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LojaBrinqueComigo
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void TextBox7TextChanged(object sender, EventArgs e)
		{
	
		}
		void TextBox13TextChanged(object sender, EventArgs e)
		{
	
		}
		void TextBox14TextChanged(object sender, EventArgs e)
		{
	
		}
		void Button1Click(object sender, EventArgs e)
		{
			//Coleta de dados: Nomes
			string brinquedo1 = textBox1.Text;
			string brinquedo2 = textBox5.Text;
			string brinquedo3 = textBox9.Text;
			string brinquedo4 = textBox13.Text;
			string brinquedo5 = textBox17.Text;
			string brinquedo6 = textBox21.Text;
			//Preços 
			double p1 = double.Parse(textBox2.Text);
			double p2 = double.Parse(textBox6.Text);
			double p3 = double.Parse(textBox10.Text);
			double p4 = double.Parse(textBox14.Text);
			double p5 = double.Parse(textBox18.Text);
			double p6 = double.Parse(textBox22.Text);
			//Estoque no início do Mês
			float ei1 = float.Parse(textBox3.Text);
			float ei2 = float.Parse(textBox7.Text);
			float ei3 = float.Parse(textBox11.Text);
			float ei4 = float.Parse(textBox15.Text);
			float ei5 = float.Parse(textBox19.Text);
			float ei6 = float.Parse(textBox23.Text);
			//Estoque no final do mês
			float ef1 = float.Parse(textBox4.Text);
			float ef2 = float.Parse(textBox8.Text);
			float ef3 = float.Parse(textBox12.Text);
			float ef4 = float.Parse(textBox16.Text);
			float ef5 = float.Parse(textBox20.Text);
			float ef6 = float.Parse(textBox24.Text);
			//Processamento quantidade de vendas
			double qv1 = ei1 - ef1;
			double qv2 = ei2 - ef2;
			double qv3 = ei3 - ef3;
			double qv4 = ei4 - ef4;
			double qv5 = ei5 - ef5;
			double qv6 = ei6 - ef6;
			//Valor total de vendas
			double tv1 = (ei1 - ef1)* p1;
			double tv2 = (ei2 - ef2)* p2;
			double tv3 = (ei3 - ef3)* p3;
			double tv4 = (ei4 - ef4)* p4;
			double tv5 = (ei5 - ef5)* p5;
			double tv6 = (ei6 - ef6)* p6;
			//Exibir resultado da quantidade de vendas
			textBox25.Text = qv1.ToString();
			textBox27.Text = qv2.ToString();
			textBox29.Text = qv3.ToString();
			textBox31.Text = qv4.ToString();
			textBox33.Text = qv5.ToString();
			textBox35.Text = qv6.ToString();
			//Resultado do valor total de vendas
			textBox26.Text = tv1.ToString("C");
			textBox28.Text = tv2.ToString("C");
			textBox30.Text = tv3.ToString("C");
			textBox32.Text = tv4.ToString("C");
			textBox34.Text = tv5.ToString("C");
			textBox36.Text = tv6.ToString("C");
			double tgv = tv1 + tv2 + tv3 + tv4 + tv5 + tv6;
			textBox37.Text = tgv.ToString("C");
			
			
		
			
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
	}
}
