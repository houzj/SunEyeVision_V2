
void FUN_18000a230(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong lVar6;
  
  puVar4 = DAT_1802b15e8;
  lVar6 = 0;
  if ((*(byte *)(param_1 + 0x10) & 3) != 0) {
    if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x18), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x20), puVar3 != puVar4)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  iVar1 = *(int *)(param_1 + 0x30);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x38);
    do {
      puVar4 = *(undefined8 **)(lVar2 + 8 + lVar6 * 8);
      puVar4[2] = 0;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      lVar6 = lVar6 + 1;
      *(undefined1 *)puVar4 = 0;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x30) = 0;
  }
  *(undefined4 *)(param_1 + 0x40) = 0;
  FUN_1800069c0(param_1 + 0x50);
  *(undefined4 *)(param_1 + 0x68) = 0;
  *(undefined4 *)(param_1 + 0x78) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar5 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar5 != 0)) {
    FUN_1801a50f0(plVar5);
  }
  return;
}

