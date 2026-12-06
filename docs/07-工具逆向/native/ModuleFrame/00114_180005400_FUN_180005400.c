
void FUN_180005400(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  
  puVar1 = DAT_1802b15e8;
  if ((*(byte *)(param_1 + 0x10) & 0xf) != 0) {
    *(undefined8 *)(param_1 + 0x20) = 0;
    if (((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) &&
       (puVar2 = *(undefined8 **)(param_1 + 0x18), puVar2 != puVar1)) {
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)puVar2 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) &&
       (puVar2 = *(undefined8 **)(param_1 + 0x28), puVar2 != puVar1)) {
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)puVar2 = 0;
    }
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar3 != 0)) {
    FUN_1801a50f0(plVar3);
    return;
  }
  return;
}

