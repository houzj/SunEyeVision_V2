
void FUN_1801cb360(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_1801d59e0();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined8 *)(lVar1 + 0x20) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x20) = *(undefined8 *)*param_3;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined8 *)(lVar1 + 0x30) = 0;
    *(undefined8 *)(lVar1 + 0x38) = 0;
  }
  return;
}

