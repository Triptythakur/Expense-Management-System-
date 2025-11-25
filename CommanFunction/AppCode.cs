using System.Reflection.Metadata;

namespace Expense_Management.CommanFunction
{
    
    public  class AppCode
    {

        public static List<string> SelectDepartement()
        {
            List<string> item = new List<string>();

            item.Add(Constant.itDepartment);
            item.Add(Constant.salesDepartment);
            item.Add(Constant.hrDepartment);
            item.Add(Constant.marcketingDepartment);
            return item;
        }

    }
}
