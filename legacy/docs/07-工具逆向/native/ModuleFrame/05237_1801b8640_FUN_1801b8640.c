
void FUN_1801b8640(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  
  FUN_1801dddf0(param_1 + 8);
  if ((*(byte *)(param_1 + 0x28) & 0x3f) != 0) {
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined4 *)(param_1 + 0x50) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x40);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x48);
    lVar4 = 0;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x40) = 0;
  }
  *(undefined4 *)(param_1 + 0x28) = 0;
  if (((*(byte *)(param_1 + 0x20) & 1) != 0) &&
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe), *plVar3 != 0)) {
    FUN_1801a50f0(plVar3);
    return;
  }
  return;
}

