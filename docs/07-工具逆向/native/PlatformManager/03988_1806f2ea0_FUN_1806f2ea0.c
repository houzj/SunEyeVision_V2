
ulonglong FUN_1806f2ea0(int param_1,longlong param_2,longlong *param_3)

{
  int *piVar1;
  ulonglong in_RAX;
  
  piVar1 = (int *)(param_2 + 0x38);
  *piVar1 = *piVar1 + -1;
  if (-1 < *piVar1) {
    in_RAX = (**(code **)(*param_3 + 0x50))(param_3);
    if ((char)in_RAX != '\0') {
      if (*(int *)(param_2 + 0x38) < *(int *)(param_2 + 0x3c)) {
        *(int *)(param_2 + 0x38) = *(int *)(param_2 + 0x38) + 1;
      }
      return (ulonglong)
             CONCAT31((int3)((uint)(param_1 * 8) >> 8),
                      *(uint *)(param_2 + 0x20) == (param_1 * 8 | 4U));
    }
  }
  return in_RAX & 0xffffffffffffff00;
}

