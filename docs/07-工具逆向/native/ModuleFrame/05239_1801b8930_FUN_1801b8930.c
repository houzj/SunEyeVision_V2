
void FUN_1801b8930(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  
  lVar5 = 0;
  FUN_1801dddf0(param_1 + 8);
  if (*(char *)(param_1 + 0x28) != '\0') {
    *(undefined4 *)(param_1 + 0x40) = 0;
    if (((*(byte *)(param_1 + 0x28) & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x30), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x38), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    *(undefined4 *)(param_1 + 0x44) = 1;
    if (((*(uint *)(param_1 + 0x28) >> 6 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x48), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  if ((*(uint *)(param_1 + 0x28) & 0x3f00) != 0) {
    *(undefined4 *)(param_1 + 0x78) = 0;
    if (((*(uint *)(param_1 + 0x28) >> 0xc & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x50), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x28) >> 0xd & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x58), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  iVar1 = *(int *)(param_1 + 0x68);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x70);
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x68) = 0;
  }
  *(undefined4 *)(param_1 + 0x28) = 0;
  if (((*(byte *)(param_1 + 0x20) & 1) != 0) &&
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe), *plVar4 != 0)) {
    FUN_1801a50f0(plVar4);
    return;
  }
  return;
}

