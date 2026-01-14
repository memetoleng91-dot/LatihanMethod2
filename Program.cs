int jumplahItem;

decimal hargaItem, diskon, TotalBayar;

static decimal hitungDiskon(int jml_item)
{
    if (jml_item == 5) return 50000;
    else if (jml_item == 10) return 75000;
    else return 0;
}

static decimal hitungTotal(int jml_item, decimal hrg_item,decimal diskon_item)
{
    return jml_item * hrg_item - diskon_item;
}

Console.Write("masukan jumlah item: ");
jumplahItem = int.Parse(Console.ReadLine());

Console.Write("masukan harga peritem: ");
hargaItem = decimal.Parse(Console.ReadLine());

diskon = hitungDiskon(jumplahItem);

TotalBayar = hitungTotal (jumplahItem, hargaItem,diskon);
Console.WriteLine($"Total yang harus dibayar adalah: {TotalBayar}");