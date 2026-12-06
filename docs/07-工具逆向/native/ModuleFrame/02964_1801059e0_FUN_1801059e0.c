
undefined8 FUN_1801059e0(longlong *param_1,longlong *param_2,longlong param_3)

{
  undefined1 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  
  if (((undefined8 *)param_2[2] == (undefined8 *)0x0) ||
     (lVar2 = (*(code *)**(undefined8 **)param_2[2])(), lVar2 == 0)) {
    uVar1 = *(undefined1 *)((longlong)param_1 + 0x89);
  }
  else {
    uVar1 = (**(code **)(*param_1 + 0x50))(param_1,lVar2);
  }
  lVar2 = (**(code **)(*param_2 + 0x30))(param_2);
  if (lVar2 == 0) {
    uVar3 = FUN_1801022b0(param_2 + 3);
  }
  else {
    uVar3 = 0;
  }
  FUN_180105070(param_1,uVar3,uVar1);
  for (; param_3 != 0; param_3 = *(longlong *)(param_3 + 0x40)) {
    uVar3 = FUN_1801022b0(param_3 + 0x20);
    uVar4 = FUN_1801022b0(param_3 + 8);
    FUN_1801051a0(param_1,uVar4,uVar3);
  }
  return 1;
}

