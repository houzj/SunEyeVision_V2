
undefined8 FUN_180160670(longlong param_1)

{
  undefined8 uVar1;
  
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  if ((*(longlong *)(param_1 + 0x90) != 0) &&
     ((*(longlong *)(param_1 + 0x68) == 0xffff ||
      (*(longlong *)(param_1 + 0x80) + 1 != *(longlong *)(param_1 + 0x68))))) {
    *(longlong *)(param_1 + 0x80) = *(longlong *)(param_1 + 0x80) + 1;
    *(longlong *)(param_1 + 0x88) =
         *(longlong *)(param_1 + 0x88) +
         (ulonglong)
         (uint)(*(int *)(param_1 + 0xd8) + 0x2e +
               *(int *)(param_1 + 0xe0) + *(int *)(param_1 + 0xdc));
    uVar1 = FUN_18015f9d0(param_1,param_1 + 0xb0,param_1 + 0x108,0,0,0,0,0,0);
    *(ulonglong *)(param_1 + 0x90) = (ulonglong)((int)uVar1 == 0);
    return uVar1;
  }
  return 0xffffff9c;
}

