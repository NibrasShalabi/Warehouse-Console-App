using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace WarehouseApp1.Application.Helpers;

public static class InputValidator
{
    // اسم (حروف + مسافات)
    public static bool IsValidName(string input)
    {
        return Regex.IsMatch(input, @"^[A-Za-z\s]{2,}$");
    }

    // سعر موجب
    public static bool IsValidPrice(string input)
    {
        return Regex.IsMatch(input, @"^\d+(\.\d{1,2})?$");
    }

    // كمية صحيحة موجبة
    public static bool IsValidQuantity(string input)
    {
        return Regex.IsMatch(input, @"^[1-9]\d*$");
    }
}
