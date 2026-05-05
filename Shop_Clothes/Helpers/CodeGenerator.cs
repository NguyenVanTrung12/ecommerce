namespace Shop_Clothes.Helpers
{
    public static class CodeGenerator
    {      
        public static string GenerateCode(int ord, int length = 5)
        {
            return ord.ToString().PadLeft(length, '0'); // Sinh mã với chiều dài cố định, thêm '0' ở bên trái
        }
    }
}
