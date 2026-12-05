
void FUN_18059ee70(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  
  if (param_1 != param_2) {
    FUN_18059f840();
    uVar1 = *(undefined8 *)(param_1 + 0x10);
    *(undefined8 *)(param_1 + 0x10) = *(undefined8 *)(param_2 + 0x10);
    *(undefined8 *)(param_2 + 0x10) = uVar1;
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_2 + 0x18);
    *(undefined8 *)(param_2 + 0x18) = uVar1;
  }
  return;
}

