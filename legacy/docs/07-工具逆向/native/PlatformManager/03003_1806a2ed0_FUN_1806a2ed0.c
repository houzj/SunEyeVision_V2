
void FUN_1806a2ed0(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1806a2f00();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x20) = *param_2;
    *(undefined8 *)(lVar1 + 0x28) = *(undefined8 *)(param_2 + 2);
  }
  return;
}

