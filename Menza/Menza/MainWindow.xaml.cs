using Menza.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;

namespace Menza
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Vendeg> ocVendegek { get; set; }
        public ObservableCollection<Leves> ocLevesek { get; set; }
        public ObservableCollection<Foetel> ocFoetelek { get; set; }
        public ObservableCollection<Desszert> ocDesszertek { get; set; }
        public ObservableCollection<NapiEtkezes> ocNapiEtkezesek { get; }
        public ObservableCollection<VendegNapiEtkezes> ocElofizetesek { get; set; }

        private readonly MenzaContext mc;
        public MainWindow()
        {
            InitializeComponent();

            mc = new MenzaContext();
            DataContext = this;
            ocVendegek = new ObservableCollection<Vendeg>(mc.Vendegek);
            ocLevesek = new ObservableCollection<Leves>(mc.Levesek);
            ocFoetelek = new ObservableCollection<Foetel>(mc.Foetelek);
            ocDesszertek = new ObservableCollection<Desszert>(mc.Desszertek);
            ocNapiEtkezesek = new ObservableCollection<NapiEtkezes>(mc.NapiEtkezes);
            ocElofizetesek = new ObservableCollection<VendegNapiEtkezes>();
            VendegFrissitess();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Vendeg v = new Vendeg();
            if (NevTb.Text.Trim().Length > 0)
            {
                v.VendegNev = NevTb.Text;
                v.Diak = (bool)DiakCb.IsChecked;
                mc.Vendegek.Add(v);
                mc.SaveChanges();

                NevTb.Clear();

                VendegFrissitess();
            }
            else { MessageBox.Show("Nincs kitöltve adat!"); }
        }

        private void VendegFrissitess()
        {
            ocVendegek.Clear();
            foreach (Vendeg v in mc.Vendegek)
            {
                ocVendegek.Add(v);
            }
        }

        private void LevesFrissitess()
        {
            ocLevesek.Clear();
            foreach (Leves l in mc.Levesek)
            {
                ocLevesek.Add(l);
            }
        }

        private void FoetelFrissitess()
        {
            ocFoetelek.Clear();
            foreach (Foetel f in mc.Foetelek)
            {
                ocFoetelek.Add(f);
            }
        }

        private void DesszertFrissitess()
        {
            ocDesszertek.Clear();
            foreach (Desszert d in mc.Desszertek)
            {
                ocDesszertek.Add(d);
            }
        }

        private void NapiEtkezesFrissitess()
        {
            ocNapiEtkezesek.Clear();
            foreach (NapiEtkezes n in mc.NapiEtkezes)
            {
                ocNapiEtkezesek.Add(n);
            }
        }

        private void LevesButton_Click(object sender, RoutedEventArgs e)
        {
            Leves l = new Leves();
            if (LevesTb.Text.Trim().Length > 0)
            {
                l.Nev = LevesTb.Text;

                mc.Levesek.Add(l);
                mc.SaveChanges();

                LevesTb.Clear();

                LevesFrissitess();
            }
            else { MessageBox.Show("Nincs kitöltve adat!"); }
        }

        private void FoetelButton_Click(object sender, RoutedEventArgs e)
        {
            Foetel f = new Foetel();
            if (FoetelTb.Text.Trim().Length > 0)
            {
                f.Nev = FoetelTb.Text;

                mc.Foetelek.Add(f);
                mc.SaveChanges();

                FoetelTb.Clear();
                FoetelFrissitess();
            }
            else { MessageBox.Show("Nincs kitöltve adat!"); }
        }

        private void DesszertButton_Click(object sender, RoutedEventArgs e)
        {
            Desszert d = new Desszert();
            if (DesszertTb.Text.Trim().Length > 0)
            {
                d.Nev = DesszertTb.Text;

                mc.Desszertek.Add(d);
                mc.SaveChanges();

                DesszertTb.Clear();
                DesszertFrissitess();
            }
            else { MessageBox.Show("Nincs kitöltve adat!"); }
        }

        private void NapimenuRogzit_Click(object sender, RoutedEventArgs e)
        {
            //To-Do: Ellenőrzés
            NapiEtkezes napiEtkezes = new NapiEtkezes()
            {
                Leves = LevesCb.SelectedItem as Leves,
                Foetel = FoetelCb.SelectedItem as Foetel,
                Desszert = DesszertCb.SelectedItem as Desszert,
                Datum = DateOnly.FromDateTime(Calendrium.SelectedDate.Value)
            };

            mc.NapiEtkezes.Add(napiEtkezes);
            mc.SaveChanges();
            NapiEtkezesFrissitess();
        }

        
        private void ElofizetesFrissitess(Vendeg v)
        {
            ocElofizetesek.Clear();
            if (v == null) return;

            var elofizetesek = mc.VendegNapiEtkezesek
                .Include(x => x.kapcsoloNapiEtkezes)
                .Where(x => x.VendegId == v.Id)
                .ToList();

            foreach (VendegNapiEtkezes vne in elofizetesek)
            {
                ocElofizetesek.Add(vne);
            }
        }

        
        private void ElofizetesFrissitess()
        {
            
            ListBox lb = null;
            if (this.FindName("VendegLb") is ListBox a) lb = a;
            else if (this.FindName("lbVendegek") is ListBox b) lb = b;

            Vendeg v = lb?.SelectedItem as Vendeg;
            ElofizetesFrissitess(v);
        }

        private void VendegLb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            var lb = sender as ListBox;
            var v = lb?.SelectedItem as Vendeg;
            ElofizetesFrissitess(v);
        }

        private void ElofizetesRogzit_Click(object sender, RoutedEventArgs e)
        {
           
            Vendeg v = null;
            NapiEtkezes n = null;

           
            if (this.FindName("VendegLb") is ListBox lb1) v = lb1.SelectedItem as Vendeg;
            else if (this.FindName("lbVendegek") is ListBox lb2) v = lb2.SelectedItem as Vendeg;

            if (this.FindName("NapiEtkezesLv") is ListView lv1) n = lv1.SelectedItem as NapiEtkezes;
            else if (this.FindName("lvNapiEtkezes") is ListView lv2) n = lv2.SelectedItem as NapiEtkezes;

            if (v == null || n == null)
            {
                MessageBox.Show("Válassz vendéget és napi menüt!");
                return;
            }
            bool letezik = mc.VendegNapiEtkezesek.Any(x => x.VendegId == v.Id && x.NapiEtkezesId == n.ID);
            if (letezik)
            {
                MessageBox.Show("Már elő van fizetve!");
                return;
            }
            VendegNapiEtkezes vne = new VendegNapiEtkezes()
            {
                VendegId = v.Id,
                NapiEtkezesId = n.ID
            };
            mc.VendegNapiEtkezesek.Add(vne);
            mc.SaveChanges();
            ElofizetesFrissitess();
        }

        private void ElofizetesTorol_Click(object sender, RoutedEventArgs e)
        {
            
            ListView lv = this.FindName("ElofizetesLv") as ListView;
            if (lv == null) lv = this.FindName("ElofizetesLv") as ListView;

            VendegNapiEtkezes vne = lv?.SelectedItem as VendegNapiEtkezes;
            if (vne == null)
            {
                MessageBox.Show("Nincs kijelölve előfizetés!");
                return;
            }
            mc.VendegNapiEtkezesek.Remove(vne);
            mc.SaveChanges();
            ElofizetesFrissitess();
        }
    }
}