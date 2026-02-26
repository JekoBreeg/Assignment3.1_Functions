using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FanstasyCharacterCreator2
{
    public partial class FantasyCharacterCreator2 : Form
    {
        // Store stats so both buttons can use them
        private int[] currentStats;
        private int currentLevel;

        public FantasyCharacterCreator2()
        {
            InitializeComponent();
            currentStats = new int[3];
            currentLevel = 1;
        }

        // ======= Custom Functions =======

        // Generate random stats based on level
        private int[] GenerateRandomStats(int level)
        {
            int[] stats = new int[3]; // Strength, Intelligence, Agility
            Random rand = new Random();

            stats[0] = rand.Next(5, level * 5); // Strength
            stats[1] = rand.Next(5, level * 5); // Intelligence
            stats[2] = rand.Next(5, level * 5); // Agility

            return stats;
        }

        // Create character description string
        private string DescribeCharacter(string name, string charClass, string race, int[] stats)
        {
            return $"{name} the {race} {charClass} has " +
                   $"Strength: {stats[0]}, Intelligence: {stats[1]}, Agility: {stats[2]}.";
        }

        // Update stats if level changes
        private int[] LevelUpCharacter(int[] stats, int oldLevel, int newLevel)
        {
            int levelDiff = newLevel - oldLevel;
            stats[0] += 2 * levelDiff; // Strength
            stats[1] += 2 * levelDiff; // Intelligence
            stats[2] += 2 * levelDiff; // Agility
            return stats;
        }

        // Calculate a single power score
        private double CalculatePowerScore(int[] stats)
        {
            return stats[0] * 1.5 + stats[1] * 1.2 + stats[2] * 1.3;
        }

        // ======= Button Event Handlers =======

        private void btnGenerateStats_Click(object sender, EventArgs e)
        {
            string name = txtCharacterName.Text;
            string charClass = txtCharacterClass.Text;
            string race = cmbRace.SelectedItem?.ToString() ?? "Human";
            int level = (int)numLevel.Value;

            // Conditional: check level
            if (level < 1)
            {
                MessageBox.Show("Level must be at least 1!");
                return;
            }

            currentLevel = level;
            currentStats = GenerateRandomStats(level);

            // Conditional: warn if Mage has high Strength
            if (charClass.ToLower() == "mage" && currentStats[0] > 20)
            {
                MessageBox.Show("Warning: High Strength for a Mage is unusual!");
            }

            // Display stats in label
            lblCharacterInfo.Text = $"Stats for {name} the {race} {charClass}:\n" +
                                    $"Strength: {currentStats[0]}\n" +
                                    $"Intelligence: {currentStats[1]}\n" +
                                    $"Agility: {currentStats[2]}\n" +
                                    $"Power Score: {CalculatePowerScore(currentStats):F2}";
        }

        private void btnDescribeCharacter_Click(object sender, EventArgs e)
        {
            string name = txtCharacterName.Text;
            string charClass = txtCharacterClass.Text;
            string race = cmbRace.SelectedItem?.ToString() ?? "Human";

            // Use previously generated stats
            if (currentStats[0] == 0 && currentStats[1] == 0 && currentStats[2] == 0)
            {
                // If stats haven't been generated yet, generate them
                currentLevel = (int)numLevel.Value;
                currentStats = GenerateRandomStats(currentLevel);
            }

            string description = DescribeCharacter(name, charClass, race, currentStats);
            lblCharacterInfo.Text = description;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}