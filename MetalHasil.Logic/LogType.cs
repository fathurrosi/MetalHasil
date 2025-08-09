using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MetalHasil.Logic
{
    public enum UkuranStuk
    {
        /*
       list.Add(new DataItem() { Code = "1", Text = "Kecil" });
            list.Add(new DataItem() { Code = "2", Text = "Besar" });
         */
        None = 0,
        Kecil = 1,
        Besar = 2
    }
    public enum TransType
    {
        Unknown = 0,
        Active = 1,
        Deleted = 2
    }
    public enum LogType
    {
        ERROR,
        WARNING,
        INFROMATION,
        UPDATE,
        INSERT,
        DELETE
    }
}
