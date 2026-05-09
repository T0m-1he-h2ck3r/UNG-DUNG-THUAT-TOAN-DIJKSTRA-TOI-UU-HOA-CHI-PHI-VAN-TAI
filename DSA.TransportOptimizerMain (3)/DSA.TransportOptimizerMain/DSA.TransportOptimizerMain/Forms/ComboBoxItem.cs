namespace DSA.TransportOptimizer.Forms
{
    // Class helper để ComboBox và ListBox lưu được cả text lẫn data
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Index { get; set; }   // dùng cho Location index
        public object Tag { get; set; }  // dùng cho Edge object

        // Constructor cho Location (lưu index)
        public ComboBoxItem(string text, int index)
        {
            Text = text;
            Index = index;
            Tag = null;
        }

        // Constructor cho Edge (lưu object)
        public ComboBoxItem(string text, object tag)
        {
            Text = text;
            Tag = tag;
            Index = -1;
        }

        public override string ToString()
        {
            return Text; // ComboBox/ListBox hiển thị text này
        }
    }
}

