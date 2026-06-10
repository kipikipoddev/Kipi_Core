namespace Core_Data;

public static class Data_Persistance_Extensions
{
    extension<T>(T data)
        where T : Persistance_Data
    {
        public T Save()
        {
            data.Check_Directory();
            File.WriteAllText(data.Path, data.Serialize());
            return data;
        }

        public T Load_If_Exist() => data.Is_Exists() ? data.Read() : data;

        private void Check_Directory()
        {
            if (!Directory.Exists(data.Folder))
                Directory.CreateDirectory(data.Folder);
        }

        private bool Is_Exists() => File.Exists(data.Path);

        private T Read() => data.Path.Deserialize_Path<T>().Set_Parents();

        private string Path => $"{data.Folder}\\{data.GetType().Name}.json";
    }
}
