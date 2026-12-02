using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    private const int SecondsPerMinute = 60;
    private const decimal StudentDiscount = 0.1m;
    private const decimal PensionerDiscount = 0.2m;
    private const decimal StaffDiscount = 0.5m;
    public string Make(string? customerName, int seconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string receipt = "";
        if (customerName != null)
        {
            if (customerName.Length > 0)
            {
                receipt = receipt + "Hej " + customerName + "!\n";
            }
            else
            {
                receipt = receipt + "Hej!\n";
            }
        }
        else
        {
            receipt = receipt + "Hej!\n";
        }
        receipt = receipt + "Kvitto för cykel " + bikeId + "\n";
        int startedMinutes = seconds / SecondsPerMinute;
          if (seconds % SecondsPerMinute != 0)
        {
            startedMinutes = startedMinutes + 1;
        }
        decimal price = 10 + startedMinutes * 2.5m;
        if (price > 250)
        {
            price = 250;
        }
        receipt = receipt + "Tid: " + startedMinutes + " påbörjade minuter\n";
        receipt = receipt + "Pris före rabatt: " + price.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal discount = 0;
        if (customerType == 1)
        {
            discount = price * StudentDiscount;
        }
        else if (customerType == 2)
        {
            discount = price * PensionerDiscount;
        }
        else if (customerType == 3)
        {
            discount = price * StaffDiscount;
        }
        if (discount > 0)
        {
            receipt = receipt + "Rabatt: " + discount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal amountToPay = price - discount;
        receipt = receipt + "Att betala: " + amountToPay.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (sendEmail)
        {
            if (email != null && email.Contains("@"))
            {
                receipt = receipt + "Skickas till " + email + "\n";
            }
            else
            {
                receipt = receipt + "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }
        return receipt;
    }
}
