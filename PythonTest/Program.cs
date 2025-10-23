using PythonTest;

class Program
{
    static void Main(string[] args)
    {
        var invoice = new Invoice("INV-001", "Alice", 1000.0, 0.19);
        Console.WriteLine(invoice);
        var result = (Invoice)PythonUtils.RunModule("py", "invoice_processor", "process_invoice", invoice);
        Console.WriteLine(result);
    }
}