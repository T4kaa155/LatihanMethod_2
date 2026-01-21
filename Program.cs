int jumlahItem, hargaItem;
decimal diskon, totalBayar;

decimal HitungDiskon(int jum_item)
{
    if (jum_item == 5)
        return 50000m;
    else if (jum_item == 10)
        return 75000m;
    else
        return 0m;
}

decimal HitungTotalBayar(int jum_item, int harga_item, decimal diskon)
{
    return (jum_item * harga_item) - diskon;
}

Console.Write("Masukkan jumlah item: ");
jumlahItem = int.Parse(Console.ReadLine());

Console.Write("Masukkan harga per item: Rp ");
hargaItem = int.Parse(Console.ReadLine());

diskon = HitungDiskon(jumlahItem);
totalBayar = HitungTotalBayar(jumlahItem, hargaItem, diskon);

Console.WriteLine($"Total bayar : Rp {totalBayar}");
