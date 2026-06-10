namespace Core_Data;

public class Missing_Child_Exception(Data parent, Type child)
    : Data_Validation_Exception(parent, child);
