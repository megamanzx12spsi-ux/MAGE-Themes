private void applyIpsPatchToolStripMenuItem_Click(object sender, EventArgs e)
{
    using OpenFileDialog ipsDialog = new OpenFileDialog
    {
        Filter = "IPS Patches (*.ips)|*.ips",
        Title = "Select IPS Patch"
    };

    if (ipsDialog.ShowDialog() != DialogResult.OK) return;

    // Replace 'currentRomPath' with MAGE's active ROM path variable
    string targetRomPath = ROM.FilePath; 

    try
    {
        IpsPatcher.ApplyIps(targetRomPath, ipsDialog.FileName);
        MessageBox.Show("IPS patch applied! Reload the ROM in MAGE to see changes.", "Success");
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Patch failed: {ex.Message}", "Error");
    }
}
