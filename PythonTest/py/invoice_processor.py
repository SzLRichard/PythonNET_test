import clr
clr.AddReference("PythonTest")
from PythonTest import Invoice

def process_invoice(invoice):
    invoice.ApplyDiscount(0.1)
    print(invoice)
    return invoice
