namespace Core_Data;

public class Data_Validation_Exception(Data parent, Type child_type)
    : Exception(
        $"Data_Validation_Exception for a parent of type{parent.GetType()} and a child of type {child_type}"
    );
