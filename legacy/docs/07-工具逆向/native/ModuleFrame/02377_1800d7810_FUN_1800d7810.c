
void FUN_1800d7810(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_180020970();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined8 *)(lVar2 + 0x20) != (undefined8 *)0x0) {
    uVar1 = ((undefined8 *)*param_3)[1];
    *(undefined8 *)(lVar2 + 0x20) = *(undefined8 *)*param_3;
    *(undefined8 *)(lVar2 + 0x28) = uVar1;
    *(undefined4 *)(lVar2 + 0x30) = 0;
    *(undefined8 *)(lVar2 + 0x38) = 0;
  }
  return;
}

