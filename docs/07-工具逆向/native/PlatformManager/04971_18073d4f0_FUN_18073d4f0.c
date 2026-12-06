
undefined8 FUN_18073d4f0(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  undefined4 uVar3;
  
  iVar2 = func_0x00018073d5a0();
  if (iVar2 != 0) {
    return 0xfffffffe;
  }
  *(undefined4 *)(param_1 + 0x48) = 2;
  lVar1 = *(longlong *)(param_1 + 0x28);
  *(undefined4 *)(param_1 + 0x1c) = 0;
  *(undefined4 *)(param_1 + 0xc) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(lVar1 + 0x28) = 0;
  *(undefined8 *)(lVar1 + 0x20) = *(undefined8 *)(lVar1 + 0x10);
  if (*(int *)(lVar1 + 0x2c) < 0) {
    *(int *)(lVar1 + 0x2c) = -*(int *)(lVar1 + 0x2c);
  }
  iVar2 = *(int *)(lVar1 + 0x2c);
  if (iVar2 == 2) {
    uVar3 = 0x39;
  }
  else {
    uVar3 = 0x71;
    if (iVar2 != 0) {
      uVar3 = 0x2a;
    }
  }
  *(undefined4 *)(lVar1 + 8) = uVar3;
  if (iVar2 == 2) {
    uVar3 = func_0x0001807399c0(0);
  }
  else {
    uVar3 = func_0x00018073e130(0,0,0);
  }
  *(undefined4 *)(param_1 + 0x4c) = uVar3;
  *(undefined4 *)(lVar1 + 0x40) = 0;
  func_0x00018073f0e0(lVar1);
  return 0;
}

