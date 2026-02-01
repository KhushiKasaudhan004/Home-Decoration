using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Home_Decoration.App_Code
{
    public class Cryptography
    {
        public string EncryptMyData(string PlainText)
        {
            string EncryptedText = "";
            char ch;
            int ASCIIValue, NewASCIIValue;
            for(int x=0;x<PlainText.Length;x++)
            {
                ch = PlainText[x];
                ASCIIValue =(int) ch;
                if(ASCIIValue>=65 && ASCIIValue <= 90)
                {
                    //Upercase
                    NewASCIIValue = 122 - ASCIIValue + 65;
                }
                else if(ASCIIValue >= 97 && ASCIIValue <= 122)
                {
                    //lowercase
                    NewASCIIValue = 122 - ASCIIValue + 97;
                }
                else if (ASCIIValue >= 48 && ASCIIValue <= 57)
                {
                    //Digit
                    NewASCIIValue = 57 - ASCIIValue + 48;
                }
                else 
                {
                    //special symbol
                    NewASCIIValue = ASCIIValue;
                }
                ch = (char)NewASCIIValue;
                EncryptedText = EncryptedText + ch;
            }
            return EncryptedText;
        }
    }
}