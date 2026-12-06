
void FUN_1800d7b00(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_180073350();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined8 *)(lVar2 + 0x20) != (undefined8 *)0x0) {
    uVar1 = ((undefined8 *)*param_3)[1];
    *(undefined8 *)(lVar2 + 0x20) = *(undefined8 *)*param_3;
    *(undefined8 *)(lVar2 + 0x28) = uVar1;
    *(undefined8 *)(lVar2 + 0x48) = 0xf;
    *(undefined8 *)(lVar2 + 0x40) = 0;
    *(undefined1 *)(lVar2 + 0x30) = 0;
  }
  return;
}

