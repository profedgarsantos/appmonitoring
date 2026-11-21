using Krypton.Toolkit;

namespace ApiDBMonitoring
{
    public partial class FrmNotify : KryptonForm
    {
        /// <summary>Evento disparado quando o usuário clica na notificação.</summary>
        public event Action? OnAbrirApp;

        private const int FADE_STEPS = 12;
        private const int FADE_INTERVAL_MS = 30;
        private int _fadeStep;
        private bool _fechando;

        private static readonly Color CorSucesso = Color.FromArgb(0, 140, 70);     // verde
        private static readonly Color CorAviso = Color.FromArgb(200, 140, 0);      // laranja/ouro
        private static readonly Color CorErro = Color.FromArgb(200, 45, 45);       // vermelho

        public FrmNotify(string titulo, string mensagem, ToolTipIcon tipo)
        {
            InitializeComponent();

            lblTitulo.Text = titulo;
            lblMensagem.Text = mensagem;
            picIcone.Image = ObterIcone(tipo);
            AplicarCor(tipo);
            AjustarLayout(mensagem, tipo);

            // Fade in
            Opacity = 0;
            _fadeStep = 0;
            timerFade.Interval = FADE_INTERVAL_MS;
            timerFade.Tick += TimerFade_Tick;
            timerFade.Start();

            // NÃO auto-fecha — o usuário fecha clicando no X

            // Clique em qualquer lugar abre o app
            pnlFundo.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) { OnAbrirApp?.Invoke(); FecharComAnimacao(); } };
            lblTitulo.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) { OnAbrirApp?.Invoke(); FecharComAnimacao(); } };
            lblMensagem.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) { OnAbrirApp?.Invoke(); FecharComAnimacao(); } };
            picIcone.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) { OnAbrirApp?.Invoke(); FecharComAnimacao(); } };
        }

        /// <summary>Exibe o form no canto inferior direito.</summary>
        public void Mostrar()
        {
            var area = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(area.Right - Width - 10, area.Bottom - Height - 10);
            Show();
        }

        private void TimerFade_Tick(object? sender, EventArgs e)
        {
            _fadeStep++;
            if (_fadeStep >= FADE_STEPS)
            {
                timerFade.Stop();
                Opacity = 1;
                return;
            }

            if (_fechando)
                Opacity = 1.0 - ((double)_fadeStep / FADE_STEPS);
            else
                Opacity = (double)_fadeStep / FADE_STEPS;
        }

        private void FecharComAnimacao()
        {
            if (_fechando) return;
            _fechando = true;
            _fadeStep = 0;
            timerFade.Tick -= TimerFade_Tick;
            timerFade.Tick += (_, _) =>
            {
                _fadeStep++;
                Opacity = 1.0 - ((double)_fadeStep / FADE_STEPS);
                if (_fadeStep >= FADE_STEPS)
                {
                    timerFade.Stop();
                    Close();
                }
            };
            timerFade.Start();
        }

        private void btnFechar_Click(object? sender, EventArgs e)
        {
            FecharComAnimacao();
        }

        private void AplicarCor(ToolTipIcon tipo)
        {
            Color cor;

            switch (tipo)
            {
                case ToolTipIcon.Info:
                    cor = CorSucesso;   // verde — notificações de sucesso
                    break;
                case ToolTipIcon.Warning:
                    cor = CorAviso;     // laranja
                    break;
                case ToolTipIcon.Error:
                    cor = CorErro;      // vermelho
                    break;
                default:
                    cor = CorSucesso;
                    break;
            }

            // Cor de fundo do painel
            pnlFundo.StateCommon.Color1 = cor;

            // Texto branco para contraste
            lblTitulo.StateCommon.ShortText.Color1 = Color.White;
            lblMensagem.ForeColor = Color.White;
            lblMensagem.BackColor = cor;

            // Botão fechar branco
            btnFechar.StateCommon.Back.Color1 = Color.Transparent;
            btnFechar.StateCommon.Border.Color1 = Color.Transparent;
            btnFechar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnFechar.OverrideDefault.Back.Color1 = Color.FromArgb(60, 255, 255, 255);
            btnFechar.OverrideFocus.Back.Color1 = Color.FromArgb(80, 255, 255, 255);

            // Botão copiar (visual claro sobre o fundo colorido)
            btnCopiar.StateCommon.Back.Color1 = Color.FromArgb(50, 255, 255, 255);
            btnCopiar.StateCommon.Border.Color1 = Color.FromArgb(180, 255, 255, 255);
            btnCopiar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnCopiar.OverrideDefault.Back.Color1 = Color.FromArgb(90, 255, 255, 255);
            btnCopiar.OverrideFocus.Back.Color1 = Color.FromArgb(110, 255, 255, 255);
        }

        private void AjustarLayout(string mensagem, ToolTipIcon tipo)
        {
            const int largura = 420;
            const int margem = 16;
            const int xTexto = 56;
            int larguraTexto = largura - xTexto - margem;

            lblTitulo.Location = new Point(xTexto, 10);
            lblTitulo.Size = new Size(larguraTexto - 40, 30);

            lblMensagem.Location = new Point(xTexto, 44);
            lblMensagem.Width = larguraTexto;

            int alturaTexto = TextRenderer.MeasureText(
                mensagem,
                lblMensagem.Font,
                new Size(larguraTexto, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 4;
            alturaTexto = Math.Clamp(alturaTexto, 24, 380);
            lblMensagem.Height = alturaTexto;

            // Botão copiar apenas para mensagens de erro/aviso
            bool mostrarCopiar = tipo == ToolTipIcon.Error || tipo == ToolTipIcon.Warning;
            btnCopiar.Visible = mostrarCopiar;

            int altura;
            if (mostrarCopiar)
            {
                btnCopiar.Location = new Point(largura - margem - btnCopiar.Width, lblMensagem.Bottom + 10);
                altura = btnCopiar.Bottom + 12;
            }
            else
            {
                altura = lblMensagem.Bottom + 16;
            }

            btnFechar.Location = new Point(largura - 34, 8);
            ClientSize = new Size(largura, altura);
        }

        private void btnCopiar_Click(object? sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText($"{lblTitulo.Text}: {lblMensagem.Text}");
                btnCopiar.Values.Text = "Copiado!";
            }
            catch
            {
                btnCopiar.Values.Text = "Falhou";
            }
        }

        private static Image ObterIcone(ToolTipIcon tipo)
        {
            switch (tipo)
            {
                case ToolTipIcon.Info:
                    return SystemIcons.Information.ToBitmap();
                case ToolTipIcon.Warning:
                    return SystemIcons.Warning.ToBitmap();
                case ToolTipIcon.Error:
                    return SystemIcons.Error.ToBitmap();
                default:
                    return SystemIcons.Application.ToBitmap();
            }
        }

        /// <summary>Método estático para disparar notificação de forma simples.</summary>
        public static void Exibir(string titulo, string mensagem, ToolTipIcon tipo = ToolTipIcon.Info)
        {
            var notify = new FrmNotify(titulo, mensagem, tipo);
            notify.Mostrar();
        }
    }
}
