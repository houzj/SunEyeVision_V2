
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016cdc0(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong *plVar5;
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
                          ,0xf0);
    local_54 = 1;
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: this == other_mutator: ");
    FUN_180193ca0(local_58,uVar3);
    FUN_180193c40(local_48);
  }
  plVar4 = (longlong *)FUN_1801ab400(param_4);
  plVar5 = (longlong *)FUN_1801ab400(param_2);
  if (plVar5 != plVar4) {
    if (*plVar4 == *plVar5) {
      lVar2 = plVar5[2];
      plVar5[2] = plVar4[2];
      plVar4[2] = lVar2;
      lVar2 = plVar5[1];
      *(int *)(plVar5 + 1) = (int)plVar4[1];
      *(int *)(plVar4 + 1) = (int)lVar2;
      uVar1 = *(undefined4 *)((longlong)plVar5 + 0xc);
      *(undefined4 *)((longlong)plVar5 + 0xc) = *(undefined4 *)((longlong)plVar4 + 0xc);
      *(undefined4 *)((longlong)plVar4 + 0xc) = uVar1;
    }
    else {
      FUN_1801956d0(plVar5,plVar4);
    }
  }
  return;
}

