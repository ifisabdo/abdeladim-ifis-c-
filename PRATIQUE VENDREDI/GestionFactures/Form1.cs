namespace GestionFactures;

public partial class Form1 : Form
{
    private readonly Database _database = new();
    private int _factureSelectionneeId;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            _database.InitialiserBaseDeDonnees();
            InitialiserComboBoxes();
            ChargerFactures();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erreur lors de l'initialisation de la base de données :\n{ex.Message}",
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void InitialiserComboBoxes()
    {
        if (cboDevise.Items.Count > 0)
            cboDevise.SelectedIndex = 0;

        if (cboDelaiPaiement.Items.Count > 0)
            cboDelaiPaiement.SelectedIndex = 0;

        if (cboMoyenPaiement.Items.Count > 0)
            cboMoyenPaiement.SelectedIndex = 0;
    }

    private void ChargerFactures()
    {
        var factures = _database.ObtenirToutesLesFactures();
        dgvFactures.DataSource = null;
        dgvFactures.DataSource = factures;

        if (dgvFactures.Columns.Count > 0)
        {
            dgvFactures.Columns["Id"].HeaderText = "ID";
            dgvFactures.Columns["Id"].FillWeight = 40;
            dgvFactures.Columns["Numero"].HeaderText = "Numéro";
            dgvFactures.Columns["DateFacture"].HeaderText = "Date";
            dgvFactures.Columns["DateFacture"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvFactures.Columns["Montant"].HeaderText = "Montant";
            dgvFactures.Columns["Montant"].DefaultCellStyle.Format = "N2";
            dgvFactures.Columns["Devise"].HeaderText = "Devise";
            dgvFactures.Columns["DelaiPaiement"].HeaderText = "Délai de paiement";
            dgvFactures.Columns["MoyenPaiement"].HeaderText = "Moyen de paiement";
            dgvFactures.Columns["Observation"].HeaderText = "Observation";
        }
    }

    private Facture? ObtenirFactureDepuisFormulaire()
    {
        if (!ValiderChampsObligatoires())
            return null;

        return new Facture
        {
            Id = _factureSelectionneeId,
            Numero = txtNumero.Text.Trim(),
            DateFacture = dtpDate.Value.Date,
            Montant = decimal.Parse(txtMontant.Text.Trim()),
            Devise = cboDevise.Text,
            DelaiPaiement = cboDelaiPaiement.Text,
            MoyenPaiement = cboMoyenPaiement.Text,
            Observation = txtObservation.Text.Trim()
        };
    }

    private bool ValiderChampsObligatoires()
    {
        if (string.IsNullOrWhiteSpace(txtNumero.Text))
        {
            MessageBox.Show("Le numéro de facture est obligatoire.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNumero.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtMontant.Text))
        {
            MessageBox.Show("Le montant est obligatoire.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMontant.Focus();
            return false;
        }

        if (!decimal.TryParse(txtMontant.Text.Trim(), out decimal montant) || montant <= 0)
        {
            MessageBox.Show("Le montant doit être un nombre décimal positif.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMontant.Focus();
            return false;
        }

        if (cboDevise.SelectedIndex < 0)
        {
            MessageBox.Show("La devise est obligatoire.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboDevise.Focus();
            return false;
        }

        if (cboDelaiPaiement.SelectedIndex < 0)
        {
            MessageBox.Show("Le délai de paiement est obligatoire.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboDelaiPaiement.Focus();
            return false;
        }

        if (cboMoyenPaiement.SelectedIndex < 0)
        {
            MessageBox.Show("Le moyen de paiement est obligatoire.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboMoyenPaiement.Focus();
            return false;
        }

        return true;
    }

    private void RemplirFormulaire(Facture facture)
    {
        _factureSelectionneeId = facture.Id;
        txtNumero.Text = facture.Numero;
        dtpDate.Value = facture.DateFacture;
        txtMontant.Text = facture.Montant.ToString("0.00");
        cboDevise.Text = facture.Devise;
        cboDelaiPaiement.Text = facture.DelaiPaiement;
        cboMoyenPaiement.Text = facture.MoyenPaiement;
        txtObservation.Text = facture.Observation;
    }

    private void ViderFormulaire()
    {
        _factureSelectionneeId = 0;
        txtNumero.Clear();
        dtpDate.Value = DateTime.Today;
        txtMontant.Clear();
        txtObservation.Clear();
        InitialiserComboBoxes();
        txtNumero.Focus();
    }

    private void btnAjouter_Click(object sender, EventArgs e)
    {
        try
        {
            var facture = ObtenirFactureDepuisFormulaire();
            if (facture == null)
                return;

            facture.Id = 0;
            _database.AjouterFacture(facture);
            ChargerFactures();
            ViderFormulaire();

            MessageBox.Show("Facture ajoutée avec succès.", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'ajout :\n{ex.Message}", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnModifier_Click(object sender, EventArgs e)
    {
        if (_factureSelectionneeId == 0)
        {
            MessageBox.Show("Veuillez sélectionner une facture à modifier.", "Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var facture = ObtenirFactureDepuisFormulaire();
            if (facture == null)
                return;

            _database.ModifierFacture(facture);
            ChargerFactures();
            ViderFormulaire();

            MessageBox.Show("Facture modifiée avec succès.", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la modification :\n{ex.Message}", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSupprimer_Click(object sender, EventArgs e)
    {
        if (_factureSelectionneeId == 0)
        {
            MessageBox.Show("Veuillez sélectionner une facture à supprimer.", "Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(
            "Êtes-vous sûr de vouloir supprimer cette facture ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            _database.SupprimerFacture(_factureSelectionneeId);
            ChargerFactures();
            ViderFormulaire();

            MessageBox.Show("Facture supprimée avec succès.", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la suppression :\n{ex.Message}", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnVider_Click(object sender, EventArgs e)
    {
        ViderFormulaire();
    }

    private void btnQuitter_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void dgvFactures_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (dgvFactures.Rows[e.RowIndex].DataBoundItem is Facture facture)
        {
            RemplirFormulaire(facture);
        }
    }
}
