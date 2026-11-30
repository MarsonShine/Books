package mememtos

import (
	"fmt"
	"strings"
	"time"
)

type MotorType int

const (
	Kawasaki MotorType = iota
	Honda
	Suzuki
	Ducati
)

type ServiceData struct {
	Id           int
	PersonalName string
	Model        MotorType
	Price        float32
	Date         time.Time
}

// 第 0 个快照表示首次修改前的状态，后续快照的下标与 Id 一致。
var snapshots = []ServiceData{{}}
var current int

func UpdateDataChange(model *ServiceData) {
	current++
	model.Id = current
	snapshots = append(snapshots[:current], *model)
}

func Undo() ServiceData {
	if current > 0 {
		current--
	}
	return snapshots[current]
}

func Redo() ServiceData {
	if current+1 < len(snapshots) {
		current++
	}
	return snapshots[current]
}

func Start() {
	mainData := ServiceData{PersonalName: "marsonshine", Model: Honda, Price: 15200, Date: time.Now()}
	UpdateDataChange(&mainData)
	fmt.Println(mainData)
	mainData = ServiceData{PersonalName: "summerzhu", Model: Kawasaki, Price: 22350, Date: time.Now()}
	UpdateDataChange(&mainData)
	fmt.Println(mainData)

	mainData = ServiceData{PersonalName: "xixi", Model: Suzuki, Price: 52220, Date: time.Now()}
	UpdateDataChange(&mainData)
	fmt.Println(mainData)

	//undo
	mainData = Undo()
	fmt.Println("1 :", mainData)
	fmt.Println(strings.Repeat("-", 100))

	mainData = Undo()
	fmt.Println("1 :", mainData)
	fmt.Println(strings.Repeat("-", 100))

	mainData = Redo()
	fmt.Println("1 :", mainData)
	fmt.Println(strings.Repeat("-", 100))

	mainData = Redo()
	fmt.Println("1 :", mainData)
	fmt.Println(strings.Repeat("-", 100))
}
