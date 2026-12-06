
void FUN_18000b7c0(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  
  if ((*(uint *)(param_1 + 0x10) & 0xdf) != 0) {
    *(undefined4 *)(param_1 + 0x18) = 1;
    *(undefined4 *)(param_1 + 0x1c) = 1;
    if (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) &&
       (lVar1 = *(longlong *)(param_1 + 0x20), lVar1 != 0)) {
      *(undefined8 *)(lVar1 + 0x18) = 0;
      *(undefined4 *)(lVar1 + 0x20) = 0;
      *(undefined4 *)(lVar1 + 0x10) = 0;
      if (((*(byte *)(lVar1 + 8) & 1) != 0) &&
         (*(longlong *)(*(ulonglong *)(lVar1 + 8) & 0xfffffffffffffffe) != 0)) {
        FUN_1801a50f0();
      }
    }
    if (((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) && (*(longlong *)(param_1 + 0x28) != 0)) {
      FUN_180008510();
    }
    if (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) && (*(longlong *)(param_1 + 0x30) != 0)) {
      FUN_180008d40();
    }
    if (((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) &&
       (lVar1 = *(longlong *)(param_1 + 0x50), lVar1 != 0)) {
      *(undefined8 *)(lVar1 + 0x18) = 0;
      *(undefined4 *)(lVar1 + 0x20) = 0;
      *(undefined4 *)(lVar1 + 0x10) = 0;
      if (((*(byte *)(lVar1 + 8) & 1) != 0) &&
         (plVar2 = (longlong *)(*(ulonglong *)(lVar1 + 8) & 0xfffffffffffffffe), *plVar2 != 0)) {
        FUN_1801a50f0(plVar2);
      }
    }
    *(undefined4 *)(param_1 + 0x58) = 0;
  }
  FUN_1800069c0(param_1 + 0x38);
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar2 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar2 != 0)) {
    FUN_1801a50f0(plVar2);
    return;
  }
  return;
}

