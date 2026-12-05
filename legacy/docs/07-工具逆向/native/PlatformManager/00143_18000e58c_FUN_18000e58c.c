
undefined8 FUN_18000e58c(int *param_1,uint param_2,longlong param_3,uint *param_4)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined4 auStackX_10 [2];
  int aiStack_28 [2];
  int iStack_20;
  longlong lStack_18;
  
  uVar5 = (ulonglong)param_2;
  if (param_2 == 0) {
    return 0xfffffffd;
  }
  if ((param_2 == 1) || (*param_1 == 0)) {
    if (param_4 != (uint *)0x0) {
      *param_4 = 0;
    }
    if (param_3 != 0) {
      uVar3 = FUN_18000dce4(param_1,param_3);
      return uVar3;
    }
  }
  else {
    iVar1 = func_0x00018000e558(param_2,auStackX_10);
    if (iVar1 == 1) {
      if (param_4 != (uint *)0x0) {
        *param_4 = (1 << ((byte)auStackX_10[0] & 0x1f)) - 1U & **(uint **)(param_1 + 4);
      }
      if (param_3 != 0) {
        uVar3 = FUN_18000e308(param_1,auStackX_10[0],param_3,0);
        return uVar3;
      }
    }
    else {
      if (param_2 == 3) {
        uVar3 = FUN_18000e470(param_1,param_3,param_4);
        return uVar3;
      }
      uVar3 = FUN_18000f260(aiStack_28);
      if ((int)uVar3 != 0) {
        return uVar3;
      }
      aiStack_28[0] = *param_1;
      iStack_20 = param_1[2];
      uVar4 = 0;
      iVar1 = aiStack_28[0] + -1;
      if (-1 < iVar1) {
        lVar6 = (longlong)iVar1 << 2;
        do {
          uVar4 = (ulonglong)*(uint *)(lVar6 + *(longlong *)(param_1 + 4)) | uVar4 << 0x1c;
          if (uVar4 < uVar5) {
            uVar2 = 0;
          }
          else {
            uVar2 = (undefined4)(uVar4 / uVar5);
            uVar4 = uVar4 - (uVar4 / uVar5 & 0xffffffff) * uVar5;
          }
          *(undefined4 *)(lVar6 + lStack_18) = uVar2;
          lVar6 = lVar6 + -4;
          iVar1 = iVar1 + -1;
        } while (-1 < iVar1);
      }
      if (param_4 != (uint *)0x0) {
        *param_4 = (uint)uVar4;
      }
      if (param_3 != 0) {
        func_0x00018000db28(aiStack_28);
        func_0x00018000e82c(aiStack_28,param_3);
      }
      FUN_18000db54(aiStack_28);
    }
  }
  return 0;
}

