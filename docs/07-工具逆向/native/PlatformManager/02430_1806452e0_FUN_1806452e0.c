
ulonglong FUN_1806452e0(longlong *param_1,undefined4 *param_2,longlong param_3,longlong param_4,
                       ulonglong param_5)

{
  ulonglong uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined4 auStackX_10 [2];
  longlong lStack_28;
  longlong lStack_20;
  
  uVar1 = param_5;
  auStackX_10[0] = *param_2;
  uVar3 = 0;
  if (param_5 != 0) {
    do {
      if (param_3 == param_4) break;
      iVar2 = (**(code **)(*param_1 + 0x30))
                        (param_1,auStackX_10,param_3,param_4,&lStack_20,&param_5,
                         (longlong)&param_5 + 2,&lStack_28);
      if (iVar2 != 0) {
        if (iVar2 == 3) {
          return param_4 + (uVar3 - param_3);
        }
        break;
      }
      if (lStack_28 == (longlong)&param_5 + 2) {
        uVar3 = uVar3 + 1;
      }
      param_3 = lStack_20;
    } while (uVar3 < uVar1);
  }
  return uVar3 & 0xffffffff;
}

