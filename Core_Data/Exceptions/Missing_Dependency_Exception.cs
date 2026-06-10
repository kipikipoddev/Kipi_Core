namespace Core_Data;

public class Missing_Dependency_Exception(Data parent, Type child_type)
    : Data_Validation_Exception(parent, child_type);
