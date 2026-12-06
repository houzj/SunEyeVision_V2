
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a8f60(longlong *param_1,longlong *param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar1 = FUN_1801ae950(param_2);
  FUN_18016beb0(param_1,uVar1);
  switch((int)param_1[1]) {
  case 1:
  case 3:
    *(int *)param_1 = (int)*param_2;
    break;
  case 2:
  case 4:
    *param_1 = *param_2;
    break;
  case 5:
  case 6:
  case 8:
  case 10:
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0xf2);
    uVar2 = FUN_180193d70(uVar2,"Unsupported");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
    break;
  case 7:
    *(char *)param_1 = (char)*param_2;
    break;
  case 9:
    if (*param_1 != *param_2) {
      FUN_180006470(*param_1,*param_2,0,0xffffffffffffffff);
    }
  }
  return;
}

