
void FUN_1801b8b50(longlong param_1)

{
  undefined8 *puVar1;
  longlong *plVar2;
  
  if ((((*(byte *)(param_1 + 0x10) & 0xe) != 0) &&
      (*(undefined8 *)(param_1 + 0x38) = 0, (*(uint *)(param_1 + 0x10) >> 1 & 1) != 0)) &&
     (puVar1 = *(undefined8 **)(param_1 + 0x30), puVar1 != DAT_1802b15e8)) {
    puVar1[2] = 0;
    if (0xf < (ulonglong)puVar1[3]) {
      puVar1 = (undefined8 *)*puVar1;
    }
    *(undefined1 *)puVar1 = 0;
  }
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar2 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar2 != 0)) {
    FUN_1801a50f0(plVar2);
    return;
  }
  return;
}

