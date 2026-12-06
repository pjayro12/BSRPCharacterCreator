using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BSRPCharacterCreator
{
    public partial class EffectPanel : UserControl
    {
        public EffectPanel()
        {
            InitializeComponent();

            effectTypeField.Items.AddRange(BSRPCharacterCreator.allEffects);
        }

        private void deleteEffectButton_Click(object sender, EventArgs e)
        {
            BSRPCharacterCreator.allEffectPanels.Remove(this);

            Dispose();
        }
    }
}
