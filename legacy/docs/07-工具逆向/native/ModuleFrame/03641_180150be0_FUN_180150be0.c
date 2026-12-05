
ulonglong FUN_180150be0(longlong *param_1,undefined4 *param_2,longlong param_3,longlong param_4,
                       ulonglong param_5)

{
  ulonglong uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined4 local_res10 [2];
  longlong local_28;
  longlong local_20;
  
  uVar1 = param_5;
  local_res10[0] = *param_2;
  uVar3 = 0;
  if (param_5 != 0) {
    do {
      if (param_3 == param_4) break;
      iVar2 = (**(code **)(*param_1 + 0x30))
                        (param_1,local_res10,param_3,param_4,&local_20,&param_5,
                         (longlong)&param_5 + 2,&local_28);
      if (iVar2 != 0) {
        if (iVar2 == 3) {
          return param_4 + (uVar3 - param_3);
        }
        break;
      }
      if (local_28 == (longlong)&param_5 + 2) {
        uVar3 = uVar3 + 1;
      }
      param_3 = local_20;
    } while (uVar3 < uVar1);
  }
  return uVar3 & 0xffffffff;
}

