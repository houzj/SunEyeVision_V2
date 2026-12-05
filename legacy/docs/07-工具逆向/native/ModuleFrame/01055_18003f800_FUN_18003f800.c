
longlong FUN_18003f800(longlong param_1)

{
  longlong lVar1;
  undefined4 local_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  local_18 = *(undefined4 *)(param_1 + 8);
  uStack_14 = *(undefined4 *)(param_1 + 0xc);
  uStack_10 = *(undefined4 *)(param_1 + 0x10);
  uStack_c = *(undefined4 *)(param_1 + 0x14);
  lVar1 = FUN_1801e4340(&local_18);
  if (lVar1 != 0) {
    *(longlong *)(param_1 + 0x18) = lVar1;
    return lVar1;
  }
  return *(longlong *)(param_1 + 0x18);
}

