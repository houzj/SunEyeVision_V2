
undefined8 FUN_1800d01c0(longlong *param_1,undefined8 param_2,longlong *param_3)

{
  longlong *plVar1;
  ulonglong uVar2;
  
  uVar2 = (((((ulonglong)*(byte *)(param_3 + 2) ^ 0xcbf29ce484222325) * 0x100000001b3 ^
            (ulonglong)*(byte *)((longlong)param_3 + 0x11)) * 0x100000001b3 ^
           (ulonglong)*(byte *)((longlong)param_3 + 0x12)) * 0x100000001b3 ^
          (ulonglong)*(byte *)((longlong)param_3 + 0x13)) * 0x100000001b3;
  uVar2 = (uVar2 >> 0x20 ^ uVar2) & param_1[5];
  if ((ulonglong)param_1[6] <= uVar2) {
    uVar2 = uVar2 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  plVar1 = (longlong *)(param_1[2] + uVar2 * 0x10);
  if ((longlong *)plVar1[1] == param_3) {
    if ((longlong *)*plVar1 == param_3) {
      *plVar1 = *param_1;
      *(longlong *)(uVar2 * 0x10 + 8 + param_1[2]) = *param_1;
    }
    else {
      plVar1[1] = param_3[1];
    }
  }
  else if ((longlong *)*plVar1 == param_3) {
    *plVar1 = *param_3;
  }
  FUN_1800d08a0(param_1,param_2,param_3);
  return param_2;
}

