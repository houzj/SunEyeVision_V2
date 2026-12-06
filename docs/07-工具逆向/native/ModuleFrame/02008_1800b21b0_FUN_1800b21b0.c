
void FUN_1800b21b0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_1800b27a0();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined8 *)(lVar2 + 0x20) != (undefined8 *)0x0) {
    uVar1 = *(undefined8 *)*param_3;
    *(undefined4 *)(lVar2 + 0x28) = 0;
    *(undefined8 *)(lVar2 + 0x20) = uVar1;
  }
  return;
}

