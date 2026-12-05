
ulonglong FUN_180021880(longlong param_1,ulonglong param_2)

{
  ulonglong in_RAX;
  ulonglong uVar1;
  
  if ((*(byte *)(param_1 + 0x18) & 2) != 0) {
    if (*(ulonglong *)(param_1 + 0x140) < param_2) {
      uVar1 = FUN_180021560(param_1,param_2);
      return uVar1;
    }
    in_RAX = FUN_180021560();
    if ((char)in_RAX != '\0') {
      uVar1 = *(longlong *)(param_1 + 0x140) - 1;
      if (param_2 < uVar1) {
        uVar1 = FUN_1800217d0(param_1,uVar1,param_2);
        return uVar1;
      }
      return CONCAT71((int7)((ulonglong)*(longlong *)(param_1 + 0x140) >> 8),1);
    }
  }
  return in_RAX & 0xffffffffffffff00;
}

