
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000df50(int *param_1,int *param_2)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (param_2 == param_1) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\Code\\vm441weihu\\Framework\\public\\include\\AlgorithmPlatformProto\\google/protobuf/repeated_field.h"
                          ,0x479);
    local_54 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: (&other) != (this): ");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  if (*param_2 != 0) {
    FUN_18000ee00(param_1,*param_1 + *param_2);
    memcpy((void *)(*(longlong *)(param_1 + 2) + ((longlong)*param_1 + 2) * 4),
           (void *)(*(longlong *)(param_2 + 2) + 8),(longlong)*param_2 << 2);
    *param_1 = *param_1 + *param_2;
  }
  return;
}

