package mediatos

import "testing"

func TestPlatformHandoff(t *testing.T) {
	station := newStationManager()
	first := &passengerTrain{mediator: station}
	second := &freightTrain{mediator: station}
	third := &passengerTrain{mediator: station}

	first.arrive()
	second.arrive()
	third.arrive()
	if len(station.trainQueue) != 2 || station.trainQueue[0] != second || station.trainQueue[1] != third {
		t.Fatalf("waiting trains: %v, want second then third", station.trainQueue)
	}

	first.depart()
	if station.isPlatformFree || len(station.trainQueue) != 1 || station.trainQueue[0] != third {
		t.Fatalf("second train failed to take the platform: free=%t, queue=%v", station.isPlatformFree, station.trainQueue)
	}
	second.depart()
	if station.isPlatformFree || len(station.trainQueue) != 0 {
		t.Fatalf("third train failed to take the platform: free=%t, queue=%v", station.isPlatformFree, station.trainQueue)
	}
	third.depart()
	if !station.isPlatformFree {
		t.Fatal("empty station did not release the platform")
	}
}
