
void FUN_1800728c0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_180073400();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x1c) != (undefined4 *)0x0) {
    uVar1 = *(undefined4 *)*param_3;
    *(undefined4 *)(lVar2 + 0x20) = 0;
    *(undefined4 *)(lVar2 + 0x1c) = uVar1;
  }
  return;
}

