
ulonglong FUN_180081c40(longlong param_1,byte *param_2)

{
  ulonglong uVar1;
  
  uVar1 = (((((((((ulonglong)*param_2 ^ 0xcbf29ce484222325) * 0x100000001b3 ^ (ulonglong)param_2[1])
                * 0x100000001b3 ^ (ulonglong)param_2[2]) * 0x100000001b3 ^ (ulonglong)param_2[3]) *
              0x100000001b3 ^ (ulonglong)param_2[4]) * 0x100000001b3 ^ (ulonglong)param_2[5]) *
            0x100000001b3 ^ (ulonglong)param_2[6]) * 0x100000001b3 ^ (ulonglong)param_2[7]) *
          0x100000001b3;
  uVar1 = (uVar1 >> 0x20 ^ uVar1) & *(ulonglong *)(param_1 + 0x28);
  if (*(ulonglong *)(param_1 + 0x30) <= uVar1) {
    uVar1 = uVar1 + (-1 - (*(ulonglong *)(param_1 + 0x28) >> 1));
  }
  return uVar1;
}

