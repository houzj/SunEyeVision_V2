
void FUN_1801b86f0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  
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
       (puVar3 = *(undefined8 **)(param_1 + 0x20), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  if ((*(uint *)(param_1 + 0x10) & 0xe00) != 0) {
    if (((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) && (*(longlong *)(param_1 + 0xc0) != 0)) {
      FUN_1801b8930();
    }
    if (((*(uint *)(param_1 + 0x10) >> 10 & 1) != 0) && (*(longlong *)(param_1 + 200) != 0)) {
      FUN_1801b8ac0();
    }
    if (((*(uint *)(param_1 + 0x10) >> 0xb & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0xd0), puVar3 != DAT_1802b15e8)) {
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
    lVar5 = lVar6;
    do {
      puVar3 = *(undefined8 **)(lVar2 + 8 + lVar5 * 8);
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      lVar5 = lVar5 + 1;
      *(undefined1 *)puVar3 = 0;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x30) = 0;
  }
  *(undefined4 *)(param_1 + 0x40) = 0;
  *(undefined4 *)(param_1 + 0x50) = 0;
  iVar1 = *(int *)(param_1 + 0x68);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x70);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x68) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x80);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x88);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x80) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x98);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0xa0);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x98) = 0;
  }
  iVar1 = *(int *)(param_1 + 0xb0);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0xb8);
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0xb0) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar4 != 0)) {
    FUN_1801a50f0(plVar4);
    return;
  }
  return;
}

