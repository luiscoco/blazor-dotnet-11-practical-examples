namespace Example.Components;
public partial class Home
{
    private int quantity = 1;
    private decimal Total => quantity * 9.5m;

    private void Add() => quantity++;
}
