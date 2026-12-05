
void FUN_18014b870(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = func_0x000180746094(0x80);
  *(undefined8 *)(param_1 + 0xf0) = uVar4;
  func_0x00018014f9a8(*(undefined8 *)(param_1 + 0x10),uVar4);
  *(longlong *)(*(longlong *)(param_1 + 0xf0) + 8) = param_1;
  lVar3 = *(longlong *)(param_1 + 0xf0);
  uVar2 = *(uint *)(lVar3 + 0x38);
  if ((((uVar2 & 0x20) != 0) && (*(uint *)(lVar3 + 0x38) = uVar2 & 0xffffffdf, (uVar2 & 1) == 0)) &&
     ((uVar2 & 0x40) != 0)) {
    piVar1 = (int *)(*(longlong *)(lVar3 + 0x10) + 0x10);
    *piVar1 = *piVar1 + -1;
  }
  return;
}

