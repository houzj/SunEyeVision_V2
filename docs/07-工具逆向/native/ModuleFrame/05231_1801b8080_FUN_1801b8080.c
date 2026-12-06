
void FUN_1801b8080(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar5 = 0;
  if ((*(byte *)(param_1 + 0x10) & 0x81) != 0) {
    if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x18), puVar3 != DAT_1802b15e8)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) && (*(longlong *)(param_1 + 0xb0) != 0)) {
      FUN_1801b8bb0();
    }
  }
  iVar1 = *(int *)(param_1 + 0x28);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x30);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x28) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x40);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x48);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x40) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x58);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x60);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x58) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x70);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x78);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x70) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x88);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x90);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x88) = 0;
  }
  iVar1 = *(int *)(param_1 + 0xa0);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0xa8);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0xa0) = 0;
  }
  iVar1 = *(int *)(param_1 + 0xc0);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 200);
    lVar6 = lVar5;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0xc0) = 0;
  }
  iVar1 = *(int *)(param_1 + 0xd8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0xe0);
    do {
      puVar3 = *(undefined8 **)(lVar2 + 8 + lVar5 * 8);
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      lVar5 = lVar5 + 1;
      *(undefined1 *)puVar3 = 0;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0xd8) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar4 != 0)) {
    FUN_1801a50f0(plVar4);
    return;
  }
  return;
}

