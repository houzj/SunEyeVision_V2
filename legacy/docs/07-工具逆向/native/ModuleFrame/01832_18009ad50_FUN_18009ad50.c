
longlong * FUN_18009ad50(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  ulonglong uVar3;
  
  uVar3 = (((((ulonglong)*(byte *)(param_3 + 2) ^ 0xcbf29ce484222325) * 0x100000001b3 ^
            (ulonglong)*(byte *)((longlong)param_3 + 0x11)) * 0x100000001b3 ^
           (ulonglong)*(byte *)((longlong)param_3 + 0x12)) * 0x100000001b3 ^
          (ulonglong)*(byte *)((longlong)param_3 + 0x13)) * 0x100000001b3;
  uVar3 = (uVar3 >> 0x20 ^ uVar3) & param_1[5];
  if ((ulonglong)param_1[6] <= uVar3) {
    uVar3 = uVar3 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  plVar2 = (longlong *)(param_1[2] + uVar3 * 0x10);
  if ((longlong *)plVar2[1] == param_3) {
    if ((longlong *)*plVar2 == param_3) {
      *plVar2 = *param_1;
      *(longlong *)(uVar3 * 0x10 + 8 + param_1[2]) = *param_1;
    }
    else {
      plVar2[1] = param_3[1];
    }
  }
  else if ((longlong *)*plVar2 == param_3) {
    *plVar2 = *param_3;
  }
  lVar1 = *param_3;
  *(longlong *)param_3[1] = lVar1;
  *(longlong *)(*param_3 + 8) = param_3[1];
  param_1[1] = param_1[1] + -1;
  FUN_18009b3b0(param_3 + 3);
  operator_delete(param_3);
  *param_2 = lVar1;
  return param_2;
}

