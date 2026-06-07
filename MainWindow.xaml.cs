using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using DiffPlex;
using DiffPlex.DiffBuilder;
using DiffPlex.DiffBuilder.Model;

namespace DiffPlexDemo
{
    public partial class MainWindow : Window
    {
        private string? _oldContent = "";
        private string? _newContent = "";
        private bool _isSplitView = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            _oldContent = """
                ABCDEFG hijklmn 01234567 _!# 98?
                
                We the people
                of the united states of america
                establish justice
                ensure domestic tranquility
                provide for the common defence
                secure the blessing of liberty
                to ourselves and our posterity
                
                Original text but delete later
                Yes
                
                Lorem ipsum dolor sit amet, consectetur adipiscing elit,
                sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.
                Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris
                nisi ut aliquip ex ea commodo consequat.
                Duis aute irure dolor in reprehenderit in
                voluptate velit esse cillum dolore eu fugiat nulla pariatur.
                Excepteur sint occaecat cupidatat non proident,
                sunt in culpa qui officia deserunt mollit
                anim id est laborum
                """;

            _newContent = """
                ABCDEFG opq rst uvw xyz 01234567 _^ 98.
                
                We the people
                in order to form a more perfect union
                establish justice
                ensure domestic tranquility
                promote the general welfare and
                secure the blessing of liberty
                to ourselves and our posterity
                do ordain and establish this constitution
                for the United States of America
                
                Lorem ipsum dolor sit amet, consectetur adipiscing elit,
                sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.
                Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris
                nisi ut aliquip ex ea commodo consequat.
                Duis aute irure dolor in reprehenderit in
                gdhd5fg velit esse cillum dolore eu fugiat nulla pariatur.
                Excepteur sint occaecat cupidatat non proident,
                sunt in culpa qui officia deserunt mollit
                anim id est laborum
                """;

            RefreshDiffView();
        }

        private void BtnLoadFiles_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                _oldContent = File.ReadAllText(openFileDialog.FileName);
                
                openFileDialog = new OpenFileDialog();
                if (openFileDialog.ShowDialog() == true)
                {
                    _newContent = File.ReadAllText(openFileDialog.FileName);
                    RefreshDiffView();
                }
            }
        }

        private void RefreshDiffView()
        {
            if (string.IsNullOrEmpty(_oldContent) || string.IsNullOrEmpty(_newContent))
                return;

            var differ = new Differ();
            var diffModel = differ.CreateLineDiffs(_oldContent, _newContent, ignoreWhiteSpace: false);

            if (_isSplitView)
            {
                DisplaySplitView(diffModel);
            }
            else
            {
                DisplayUnifiedView(diffModel);
            }
        }

        private void DisplayUnifiedView(DiffResult diffModel)
        {
            var items = new List<DiffLineItem>();
            int lineNumberOld = 1;
            int lineNumberNew = 1;

            foreach (var line in diffModel.Lines)
            {
                switch (line.Type)
                {
                    case ChangeType.Deleted:
                        items.Add(new DiffLineItem
                        {
                            LineNumber = $"- {lineNumberOld}",
                            Content = line.Text,
                            Type = 0 // Red for deleted
                        });
                        lineNumberOld++;
                        break;
                    case ChangeType.Inserted:
                        items.Add(new DiffLineItem
                        {
                            LineNumber = $"+ {lineNumberNew}",
                            Content = line.Text,
                            Type = 1 // Green for inserted
                        });
                        lineNumberNew++;
                        break;
                    case ChangeType.Unchanged:
                        items.Add(new DiffLineItem
                        {
                            LineNumber = lineNumberOld.ToString(),
                            Content = line.Text,
                            Type = 2 // White for unchanged
                        });
                        lineNumberOld++;
                        lineNumberNew++;
                        break;
                    case ChangeType.Imaginary:
                        break;
                }
            }

            UnifiedDataGrid.ItemsSource = items;
        }

        private void DisplaySplitView(DiffResult diffModel)
        {
            var oldItems = new List<DiffLineItem>();
            var newItems = new List<DiffLineItem>();
            int lineNumberOld = 1;
            int lineNumberNew = 1;

            foreach (var line in diffModel.Lines)
            {
                switch (line.Type)
                {
                    case ChangeType.Deleted:
                        oldItems.Add(new DiffLineItem
                        {
                            LineNumber = $"- {lineNumberOld}",
                            Content = line.Text,
                            Type = 0 // Red for deleted
                        });
                        lineNumberOld++;
                        break;
                    case ChangeType.Inserted:
                        newItems.Add(new DiffLineItem
                        {
                            LineNumber = $"+ {lineNumberNew}",
                            Content = line.Text,
                            Type = 1 // Green for inserted
                        });
                        lineNumberNew++;
                        break;
                    case ChangeType.Unchanged:
                        oldItems.Add(new DiffLineItem
                        {
                            LineNumber = lineNumberOld.ToString(),
                            Content = line.Text,
                            Type = 2
                        });
                        newItems.Add(new DiffLineItem
                        {
                            LineNumber = lineNumberNew.ToString(),
                            Content = line.Text,
                            Type = 2
                        });
                        lineNumberOld++;
                        lineNumberNew++;
                        break;
                    case ChangeType.Imaginary:
                        break;
                }
            }

            OldDataGrid.ItemsSource = oldItems;
            NewDataGrid.ItemsSource = newItems;
        }

        private void BtnSwitchMode_Click(object sender, RoutedEventArgs e)
        {
            _isSplitView = !_isSplitView;

            if (_isSplitView)
            {
                UnifiedViewBorder.Visibility = Visibility.Collapsed;
                SplitViewOldBorder.Visibility = Visibility.Visible;
                SplitViewNewBorder.Visibility = Visibility.Visible;
                CmbViewMode.SelectedIndex = 1;
            }
            else
            {
                UnifiedViewBorder.Visibility = Visibility.Visible;
                SplitViewOldBorder.Visibility = Visibility.Collapsed;
                SplitViewNewBorder.Visibility = Visibility.Collapsed;
                CmbViewMode.SelectedIndex = 0;
            }

            RefreshDiffView();
        }

        private void CmbViewMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbViewMode.SelectedIndex == 0 && _isSplitView)
            {
                BtnSwitchMode_Click(null, null);
            }
            else if (CmbViewMode.SelectedIndex == 1 && !_isSplitView)
            {
                BtnSwitchMode_Click(null, null);
            }
        }

        private void ChkCollapse_Checked(object sender, RoutedEventArgs e)
        {
            // TODO: Implement collapse unchanged sections
            MessageBox.Show("Collapse unchanged sections feature coming soon!", "Feature");
        }

        private void ChkCollapse_Unchecked(object sender, RoutedEventArgs e)
        {
            // TODO: Implement collapse unchanged sections
        }

        private void BtnTestWindow_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("DiffPlex WPF Demo\n\nVersion 1.0\n.NET 8.0", "Test Window");
        }
    }

    public class DiffLineItem
    {
        public string? LineNumber { get; set; }
        public string? Content { get; set; }
        public int Type { get; set; } // 0 = deleted (red), 1 = inserted (green), 2 = unchanged
    }
}