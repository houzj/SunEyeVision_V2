
void FUN_1801a7870(undefined8 param_1,undefined8 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1801ace30();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined8 *)(lVar1 + 0x20) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x20) = *param_2;
  }
  return;
}

