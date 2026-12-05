
void FUN_1801b8500(longlong param_1)

{
  undefined8 *puVar1;
  longlong *plVar2;
  
  if (*(char *)(param_1 + 0x10) != '\0') {
    if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
       (puVar1 = *(undefined8 **)(param_1 + 0x18), puVar1 != DAT_1802b15e8)) {
      puVar1[2] = 0;
      if (0xf < (ulonglong)puVar1[3]) {
        puVar1 = (undefined8 *)*puVar1;
      }
      *(undefined1 *)puVar1 = 0;
    }
    *(undefined4 *)(param_1 + 0x20) = 0;
    *(undefined4 *)(param_1 + 0x24) = 1;
    *(undefined4 *)(param_1 + 0x38) = 1;
    if (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) &&
       (puVar1 = *(undefined8 **)(param_1 + 0x28), puVar1 != DAT_1802b15e8)) {
      puVar1[2] = 0;
      if (0xf < (ulonglong)puVar1[3]) {
        puVar1 = (undefined8 *)*puVar1;
      }
      *(undefined1 *)puVar1 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) &&
       (puVar1 = *(undefined8 **)(param_1 + 0x30), puVar1 != DAT_1802b15e8)) {
      puVar1[2] = 0;
      if (0xf < (ulonglong)puVar1[3]) {
        puVar1 = (undefined8 *)*puVar1;
      }
      *(undefined1 *)puVar1 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) &&
       (puVar1 = *(undefined8 **)(param_1 + 0x40), puVar1 != DAT_1802b15e8)) {
      puVar1[2] = 0;
      if (0xf < (ulonglong)puVar1[3]) {
        puVar1 = (undefined8 *)*puVar1;
      }
      *(undefined1 *)puVar1 = 0;
    }
    *(undefined4 *)(param_1 + 0x3c) = 0;
  }
  if ((*(uint *)(param_1 + 0x10) & 0x300) != 0) {
    if (((*(uint *)(param_1 + 0x10) >> 8 & 1) != 0) &&
       (puVar1 = *(undefined8 **)(param_1 + 0x48), puVar1 != DAT_1802b15e8)) {
      puVar1[2] = 0;
      if (0xf < (ulonglong)puVar1[3]) {
        puVar1 = (undefined8 *)*puVar1;
      }
      *(undefined1 *)puVar1 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) && (*(longlong *)(param_1 + 0x50) != 0)) {
      FUN_1801b8640();
    }
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar2 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar2 != 0)) {
    FUN_1801a50f0(plVar2);
    return;
  }
  return;
}

