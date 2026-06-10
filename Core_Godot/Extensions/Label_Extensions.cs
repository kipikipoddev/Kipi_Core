namespace Core_Godot;

public static class Label_Extensions
{
    extension(Label label)
    {
        public void Set_Data(Int_Data data)
        {
            label.Visible = data != null;
            label.Text = data?.Value.ToString();
        }

        public void Set_Data(Range_Data data) => label.Text = $"{data.Value} / {data.Max}";
    }
}
