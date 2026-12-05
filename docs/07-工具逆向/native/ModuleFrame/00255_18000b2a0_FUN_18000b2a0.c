
undefined1 * FUN_18000b2a0(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  longlong lVar1;
  undefined1 *puVar2;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    lVar1 = *(longlong *)(param_1 + 0x18);
    *param_3 = 8;
    param_3 = (undefined1 *)thunk_FUN_1801a7420(lVar1 >> 0x3f ^ lVar1 * 2,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    param_3 = (undefined1 *)FUN_180001db0(2,*(undefined4 *)(param_1 + 0x20),param_3);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    puVar2 = (undefined1 *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
    return puVar2;
  }
  return param_3;
}

