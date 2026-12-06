
void FUN_18073dd20(longlong param_1)

{
  int *piVar1;
  longlong lVar2;
  uint uVar3;
  
  lVar2 = *(longlong *)(param_1 + 0x28);
  func_0x00018073eea0(lVar2);
  uVar3 = *(uint *)(lVar2 + 0x28);
  if (*(uint *)(param_1 + 0x18) < *(uint *)(lVar2 + 0x28)) {
    uVar3 = *(uint *)(param_1 + 0x18);
  }
  if (uVar3 != 0) {
    func_0x000180746604(*(undefined8 *)(param_1 + 0x10),*(undefined8 *)(lVar2 + 0x20),uVar3);
    *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + (ulonglong)uVar3;
    *(longlong *)(lVar2 + 0x20) = *(longlong *)(lVar2 + 0x20) + (ulonglong)uVar3;
    *(int *)(param_1 + 0x1c) = *(int *)(param_1 + 0x1c) + uVar3;
    *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) - uVar3;
    piVar1 = (int *)(lVar2 + 0x28);
    *piVar1 = *piVar1 - uVar3;
    if (*piVar1 == 0) {
      *(undefined8 *)(lVar2 + 0x20) = *(undefined8 *)(lVar2 + 0x10);
    }
  }
  return;
}

