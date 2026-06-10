namespace Core_Data;

public class Invalid_Parent_Exception(Data parent, Data child)
    : Data_Validation_Exception(parent, child.GetType());
