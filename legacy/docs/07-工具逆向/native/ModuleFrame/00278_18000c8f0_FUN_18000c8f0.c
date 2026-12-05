
void FUN_18000c8f0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  
  lVar5 = 0;
  *(undefined4 *)(param_1 + 0x30) = 0;
  iVar1 = *(int *)(param_1 + 0x20);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x28);
    do {
      puVar3 = *(undefined8 **)(lVar2 + 8 + lVar5 * 8);
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      lVar5 = lVar5 + 1;
      *(undefined1 *)puVar3 = 0;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x20) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar4 != 0)) {
    FUN_1801a50f0(plVar4);
    return;
  }
  return;
}

