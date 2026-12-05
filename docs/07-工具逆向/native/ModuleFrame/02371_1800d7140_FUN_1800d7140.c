
void FUN_1800d7140(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  undefined8 uVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = FUN_18007f150();
  *(undefined2 *)(lVar3 + 0x18) = 0;
  if ((undefined8 *)(lVar3 + 0x20) != (undefined8 *)0x0) {
    uVar1 = *(undefined8 *)*param_3;
    uVar2 = ((undefined8 *)*param_3)[1];
    *(undefined8 *)(lVar3 + 0x30) = 0;
    *(undefined8 *)(lVar3 + 0x20) = uVar1;
    *(undefined8 *)(lVar3 + 0x28) = uVar2;
  }
  return;
}

