namespace GestionFactures;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblTitre = new Label();
        grpSaisie = new GroupBox();
        lblNumero = new Label();
        txtNumero = new TextBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblMontant = new Label();
        txtMontant = new TextBox();
        lblDevise = new Label();
        cboDevise = new ComboBox();
        lblDelai = new Label();
        cboDelaiPaiement = new ComboBox();
        lblMoyen = new Label();
        cboMoyenPaiement = new ComboBox();
        lblObservation = new Label();
        txtObservation = new TextBox();
        panelBoutons = new Panel();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnSupprimer = new Button();
        btnVider = new Button();
        btnQuitter = new Button();
        grpListe = new GroupBox();
        dgvFactures = new DataGridView();
        panelHeader.SuspendLayout();
        grpSaisie.SuspendLayout();
        panelBoutons.SuspendLayout();
        grpListe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFactures).BeginInit();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(44, 62, 80);
        panelHeader.Controls.Add(lblTitre);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(984, 60);
        panelHeader.TabIndex = 0;
        // 
        // lblTitre
        // 
        lblTitre.AutoSize = true;
        lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(20, 14);
        lblTitre.Name = "lblTitre";
        lblTitre.Size = new Size(248, 30);
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Gestion des Factures";
        // 
        // grpSaisie
        // 
        grpSaisie.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSaisie.Controls.Add(lblNumero);
        grpSaisie.Controls.Add(txtNumero);
        grpSaisie.Controls.Add(lblDate);
        grpSaisie.Controls.Add(dtpDate);
        grpSaisie.Controls.Add(lblMontant);
        grpSaisie.Controls.Add(txtMontant);
        grpSaisie.Controls.Add(lblDevise);
        grpSaisie.Controls.Add(cboDevise);
        grpSaisie.Controls.Add(lblDelai);
        grpSaisie.Controls.Add(cboDelaiPaiement);
        grpSaisie.Controls.Add(lblMoyen);
        grpSaisie.Controls.Add(cboMoyenPaiement);
        grpSaisie.Controls.Add(lblObservation);
        grpSaisie.Controls.Add(txtObservation);
        grpSaisie.Controls.Add(panelBoutons);
        grpSaisie.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpSaisie.ForeColor = Color.FromArgb(44, 62, 80);
        grpSaisie.Location = new Point(12, 70);
        grpSaisie.Name = "grpSaisie";
        grpSaisie.Size = new Size(960, 210);
        grpSaisie.TabIndex = 1;
        grpSaisie.TabStop = false;
        grpSaisie.Text = "Saisie de la facture";
        // 
        // lblNumero
        // 
        lblNumero.AutoSize = true;
        lblNumero.Font = new Font("Segoe UI", 9F);
        lblNumero.Location = new Point(20, 35);
        lblNumero.Name = "lblNumero";
        lblNumero.Size = new Size(54, 15);
        lblNumero.TabIndex = 0;
        lblNumero.Text = "Numéro :";
        // 
        // txtNumero
        // 
        txtNumero.Font = new Font("Segoe UI", 9F);
        txtNumero.Location = new Point(20, 53);
        txtNumero.Name = "txtNumero";
        txtNumero.Size = new Size(180, 23);
        txtNumero.TabIndex = 1;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9F);
        lblDate.Location = new Point(220, 35);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(37, 15);
        lblDate.TabIndex = 2;
        lblDate.Text = "Date :";
        // 
        // dtpDate
        // 
        dtpDate.Font = new Font("Segoe UI", 9F);
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(220, 53);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(180, 23);
        dtpDate.TabIndex = 3;
        // 
        // lblMontant
        // 
        lblMontant.AutoSize = true;
        lblMontant.Font = new Font("Segoe UI", 9F);
        lblMontant.Location = new Point(420, 35);
        lblMontant.Name = "lblMontant";
        lblMontant.Size = new Size(56, 15);
        lblMontant.TabIndex = 4;
        lblMontant.Text = "Montant :";
        // 
        // txtMontant
        // 
        txtMontant.Font = new Font("Segoe UI", 9F);
        txtMontant.Location = new Point(420, 53);
        txtMontant.Name = "txtMontant";
        txtMontant.Size = new Size(180, 23);
        txtMontant.TabIndex = 5;
        // 
        // lblDevise
        // 
        lblDevise.AutoSize = true;
        lblDevise.Font = new Font("Segoe UI", 9F);
        lblDevise.Location = new Point(620, 35);
        lblDevise.Name = "lblDevise";
        lblDevise.Size = new Size(47, 15);
        lblDevise.TabIndex = 6;
        lblDevise.Text = "Devise :";
        // 
        // cboDevise
        // 
        cboDevise.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDevise.Font = new Font("Segoe UI", 9F);
        cboDevise.FormattingEnabled = true;
        cboDevise.Items.AddRange(new object[] { "EUR", "USD", "GBP", "CHF", "MAD", "XOF" });
        cboDevise.Location = new Point(620, 53);
        cboDevise.Name = "cboDevise";
        cboDevise.Size = new Size(180, 23);
        cboDevise.TabIndex = 7;
        // 
        // lblDelai
        // 
        lblDelai.AutoSize = true;
        lblDelai.Font = new Font("Segoe UI", 9F);
        lblDelai.Location = new Point(20, 90);
        lblDelai.Name = "lblDelai";
        lblDelai.Size = new Size(99, 15);
        lblDelai.TabIndex = 8;
        lblDelai.Text = "Délai de paiement :";
        // 
        // cboDelaiPaiement
        // 
        cboDelaiPaiement.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDelaiPaiement.Font = new Font("Segoe UI", 9F);
        cboDelaiPaiement.FormattingEnabled = true;
        cboDelaiPaiement.Items.AddRange(new object[] { "Comptant", "30 jours", "45 jours", "60 jours", "90 jours" });
        cboDelaiPaiement.Location = new Point(20, 108);
        cboDelaiPaiement.Name = "cboDelaiPaiement";
        cboDelaiPaiement.Size = new Size(180, 23);
        cboDelaiPaiement.TabIndex = 9;
        // 
        // lblMoyen
        // 
        lblMoyen.AutoSize = true;
        lblMoyen.Font = new Font("Segoe UI", 9F);
        lblMoyen.Location = new Point(220, 90);
        lblMoyen.Name = "lblMoyen";
        lblMoyen.Size = new Size(109, 15);
        lblMoyen.TabIndex = 10;
        lblMoyen.Text = "Moyen de paiement :";
        // 
        // cboMoyenPaiement
        // 
        cboMoyenPaiement.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMoyenPaiement.Font = new Font("Segoe UI", 9F);
        cboMoyenPaiement.FormattingEnabled = true;
        cboMoyenPaiement.Items.AddRange(new object[] { "Espèces", "Chèque", "Virement", "Carte bancaire", "Prélèvement" });
        cboMoyenPaiement.Location = new Point(220, 108);
        cboMoyenPaiement.Name = "cboMoyenPaiement";
        cboMoyenPaiement.Size = new Size(180, 23);
        cboMoyenPaiement.TabIndex = 11;
        // 
        // lblObservation
        // 
        lblObservation.AutoSize = true;
        lblObservation.Font = new Font("Segoe UI", 9F);
        lblObservation.Location = new Point(420, 90);
        lblObservation.Name = "lblObservation";
        lblObservation.Size = new Size(75, 15);
        lblObservation.TabIndex = 12;
        lblObservation.Text = "Observation :";
        // 
        // txtObservation
        // 
        txtObservation.Font = new Font("Segoe UI", 9F);
        txtObservation.Location = new Point(420, 108);
        txtObservation.Name = "txtObservation";
        txtObservation.Size = new Size(380, 23);
        txtObservation.TabIndex = 13;
        // 
        // panelBoutons
        // 
        panelBoutons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        panelBoutons.Controls.Add(btnAjouter);
        panelBoutons.Controls.Add(btnModifier);
        panelBoutons.Controls.Add(btnSupprimer);
        panelBoutons.Controls.Add(btnVider);
        panelBoutons.Controls.Add(btnQuitter);
        panelBoutons.Location = new Point(20, 150);
        panelBoutons.Name = "panelBoutons";
        panelBoutons.Size = new Size(920, 45);
        panelBoutons.TabIndex = 14;
        // 
        // btnAjouter
        // 
        btnAjouter.BackColor = Color.FromArgb(39, 174, 96);
        btnAjouter.FlatAppearance.BorderSize = 0;
        btnAjouter.FlatStyle = FlatStyle.Flat;
        btnAjouter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAjouter.ForeColor = Color.White;
        btnAjouter.Location = new Point(0, 5);
        btnAjouter.Name = "btnAjouter";
        btnAjouter.Size = new Size(120, 35);
        btnAjouter.TabIndex = 0;
        btnAjouter.Text = "Ajouter";
        btnAjouter.UseVisualStyleBackColor = false;
        btnAjouter.Click += btnAjouter_Click;
        // 
        // btnModifier
        // 
        btnModifier.BackColor = Color.FromArgb(41, 128, 185);
        btnModifier.FlatAppearance.BorderSize = 0;
        btnModifier.FlatStyle = FlatStyle.Flat;
        btnModifier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnModifier.ForeColor = Color.White;
        btnModifier.Location = new Point(130, 5);
        btnModifier.Name = "btnModifier";
        btnModifier.Size = new Size(120, 35);
        btnModifier.TabIndex = 1;
        btnModifier.Text = "Modifier";
        btnModifier.UseVisualStyleBackColor = false;
        btnModifier.Click += btnModifier_Click;
        // 
        // btnSupprimer
        // 
        btnSupprimer.BackColor = Color.FromArgb(192, 57, 43);
        btnSupprimer.FlatAppearance.BorderSize = 0;
        btnSupprimer.FlatStyle = FlatStyle.Flat;
        btnSupprimer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSupprimer.ForeColor = Color.White;
        btnSupprimer.Location = new Point(260, 5);
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.Size = new Size(120, 35);
        btnSupprimer.TabIndex = 2;
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.UseVisualStyleBackColor = false;
        btnSupprimer.Click += btnSupprimer_Click;
        // 
        // btnVider
        // 
        btnVider.BackColor = Color.FromArgb(149, 165, 166);
        btnVider.FlatAppearance.BorderSize = 0;
        btnVider.FlatStyle = FlatStyle.Flat;
        btnVider.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnVider.ForeColor = Color.White;
        btnVider.Location = new Point(390, 5);
        btnVider.Name = "btnVider";
        btnVider.Size = new Size(120, 35);
        btnVider.TabIndex = 3;
        btnVider.Text = "Vider";
        btnVider.UseVisualStyleBackColor = false;
        btnVider.Click += btnVider_Click;
        // 
        // btnQuitter
        // 
        btnQuitter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnQuitter.BackColor = Color.FromArgb(127, 140, 141);
        btnQuitter.FlatAppearance.BorderSize = 0;
        btnQuitter.FlatStyle = FlatStyle.Flat;
        btnQuitter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnQuitter.ForeColor = Color.White;
        btnQuitter.Location = new Point(800, 5);
        btnQuitter.Name = "btnQuitter";
        btnQuitter.Size = new Size(120, 35);
        btnQuitter.TabIndex = 4;
        btnQuitter.Text = "Quitter";
        btnQuitter.UseVisualStyleBackColor = false;
        btnQuitter.Click += btnQuitter_Click;
        // 
        // grpListe
        // 
        grpListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpListe.Controls.Add(dgvFactures);
        grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpListe.ForeColor = Color.FromArgb(44, 62, 80);
        grpListe.Location = new Point(12, 290);
        grpListe.Name = "grpListe";
        grpListe.Size = new Size(960, 350);
        grpListe.TabIndex = 2;
        grpListe.TabStop = false;
        grpListe.Text = "Liste des factures";
        // 
        // dgvFactures
        // 
        dgvFactures.AllowUserToAddRows = false;
        dgvFactures.AllowUserToDeleteRows = false;
        dgvFactures.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvFactures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvFactures.BackgroundColor = Color.White;
        dgvFactures.BorderStyle = BorderStyle.None;
        dgvFactures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvFactures.Location = new Point(15, 28);
        dgvFactures.MultiSelect = false;
        dgvFactures.Name = "dgvFactures";
        dgvFactures.ReadOnly = true;
        dgvFactures.RowHeadersVisible = false;
        dgvFactures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFactures.Size = new Size(930, 310);
        dgvFactures.TabIndex = 0;
        dgvFactures.CellClick += dgvFactures_CellClick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 240, 241);
        ClientSize = new Size(984, 651);
        Controls.Add(grpListe);
        Controls.Add(grpSaisie);
        Controls.Add(panelHeader);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(900, 600);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "GestionFactures";
        Load += Form1_Load;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        grpSaisie.ResumeLayout(false);
        grpSaisie.PerformLayout();
        panelBoutons.ResumeLayout(false);
        grpListe.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvFactures).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel panelHeader;
    private Label lblTitre;
    private GroupBox grpSaisie;
    private Label lblNumero;
    private TextBox txtNumero;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Label lblMontant;
    private TextBox txtMontant;
    private Label lblDevise;
    private ComboBox cboDevise;
    private Label lblDelai;
    private ComboBox cboDelaiPaiement;
    private Label lblMoyen;
    private ComboBox cboMoyenPaiement;
    private Label lblObservation;
    private TextBox txtObservation;
    private Panel panelBoutons;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnVider;
    private Button btnQuitter;
    private GroupBox grpListe;
    private DataGridView dgvFactures;
}
