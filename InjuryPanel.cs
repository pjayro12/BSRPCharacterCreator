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
    public partial class InjuryPanel : UserControl
    {
        public InjuryPanel()
        {
            InitializeComponent();

            limbTypeField.Items.AddRange(BSRPCharacterCreator.allLimbs);
            injuryTypeField.Items.AddRange(BSRPCharacterCreator.allInjuryTypes);
        }

        private void deleteInjuryButton_Click(object sender, EventArgs e)
        {
            BSRPCharacterCreator.allInjuryPanels.Remove(this);

            Dispose();
        }
    }
}
