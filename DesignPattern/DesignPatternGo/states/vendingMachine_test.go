package states

import "testing"

func TestPaymentBelowPrice(t *testing.T) {
	machine := newVendingMachine(1, 10)
	if err := machine.requestItem(); err != nil {
		t.Fatal(err)
	}
	if err := machine.insertMoney(9); err == nil {
		t.Error("underpayment was accepted")
	}
	if err := machine.dispenseItem(); err == nil || machine.itemCount != 1 {
		t.Fatalf("dispense after underpayment: err=%v, stock=%d", err, machine.itemCount)
	}
	if err := machine.insertMoney(10); err != nil {
		t.Fatalf("retry with exact price: %v", err)
	}
	if err := machine.dispenseItem(); err != nil || machine.itemCount != 0 {
		t.Fatalf("dispense after payment: err=%v, stock=%d", err, machine.itemCount)
	}
	if err := machine.dispenseItem(); err == nil {
		t.Fatal("dispensed a second item")
	}
}
