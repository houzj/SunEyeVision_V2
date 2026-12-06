
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016ced0(longlong param_1,longlong *param_2,longlong param_3,longlong *param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (param_1 != param_3) {
    local_58[0] = 0;
    uVar3 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/reflection_internal.h"
                          ,0x166);
    local_54 = 1;
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: this == other_mutator: ");
    FUN_180193ca0(local_58,uVar3);
    FUN_180193c40(local_48);
  }
  if (param_2 != param_4) {
    if (*param_4 == *param_2) {
      lVar2 = param_2[2];
      param_2[2] = param_4[2];
      param_4[2] = lVar2;
      lVar2 = param_2[1];
      *(int *)(param_2 + 1) = (int)param_4[1];
      *(int *)(param_4 + 1) = (int)lVar2;
      uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
      *(undefined4 *)((longlong)param_2 + 0xc) = *(undefined4 *)((longlong)param_4 + 0xc);
      *(undefined4 *)((longlong)param_4 + 0xc) = uVar1;
    }
    else {
      FUN_1801956d0(param_2,param_4);
    }
  }
  return;
}

