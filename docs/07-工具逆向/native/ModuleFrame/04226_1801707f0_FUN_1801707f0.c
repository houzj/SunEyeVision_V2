
void FUN_1801707f0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_18018ca30();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x20) = *(undefined4 *)*param_3;
    *(undefined8 *)(lVar1 + 0x40) = 0xf;
    *(undefined8 *)(lVar1 + 0x38) = 0;
    *(undefined1 *)(lVar1 + 0x28) = 0;
  }
  return;
}

