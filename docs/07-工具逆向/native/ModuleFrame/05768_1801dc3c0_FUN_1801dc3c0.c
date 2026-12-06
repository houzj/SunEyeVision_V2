
void FUN_1801dc3c0(undefined8 param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_1801e31a0();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x20) = *param_2;
    uVar1 = *(undefined8 *)(param_2 + 4);
    *(undefined8 *)(lVar2 + 0x28) = *(undefined8 *)(param_2 + 2);
    *(undefined8 *)(lVar2 + 0x30) = uVar1;
    *(undefined8 *)(lVar2 + 0x38) = *(undefined8 *)(param_2 + 6);
  }
  return;
}

