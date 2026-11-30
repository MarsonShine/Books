package mememtos

import "testing"

func resetHistory(t *testing.T) {
	previous, position := snapshots, current
	t.Cleanup(func() { snapshots, current = previous, position })
	snapshots, current = []ServiceData{{}}, 0
}

func TestEmptyHistory(t *testing.T) {
	resetHistory(t)
	for _, move := range []func() ServiceData{Undo, Redo} {
		if got := move(); got != (ServiceData{}) {
			t.Fatalf("empty history returned %+v", got)
		}
	}
}

func TestEditingAfterUndo(t *testing.T) {
	resetHistory(t)
	first := ServiceData{PersonalName: "first"}
	second := ServiceData{PersonalName: "second"}
	third := ServiceData{PersonalName: "third"}
	UpdateDataChange(&first)
	UpdateDataChange(&second)
	UpdateDataChange(&third)
	if first.Id != 1 || second.Id != 2 || third.Id != 3 {
		t.Fatalf("snapshot IDs: %d, %d, %d", first.Id, second.Id, third.Id)
	}

	if got := Undo(); got != second {
		t.Fatalf("undo returned %+v, want %+v", got, second)
	}
	if got := Redo(); got != third {
		t.Fatalf("redo returned %+v, want %+v", got, third)
	}
	Undo()
	Undo()
	replacement := ServiceData{PersonalName: "replacement"}
	UpdateDataChange(&replacement)
	if got := Redo(); got != replacement {
		t.Fatalf("redo after new edit returned %+v, want %+v", got, replacement)
	}
	if got := Undo(); got != first {
		t.Fatalf("undo new edit returned %+v, want %+v", got, first)
	}
	if got := Undo(); got != (ServiceData{}) {
		t.Fatalf("undo first edit returned %+v", got)
	}
	if got := Undo(); got != (ServiceData{}) {
		t.Fatalf("undo at the start returned %+v", got)
	}
	if got := Redo(); got != first {
		t.Fatalf("redo from the start returned %+v, want %+v", got, first)
	}
}
