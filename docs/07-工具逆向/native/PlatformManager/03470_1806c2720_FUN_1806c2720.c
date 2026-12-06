
void FUN_1806c2720(undefined8 param_1,undefined8 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1806dec30();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined8 *)(lVar1 + 0x20) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x20) = *param_2;
  }
  return;
}

