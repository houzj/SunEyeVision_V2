
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_1801a8640(longlong *param_1,longlong *param_2)

{
  int iVar1;
  undefined8 uVar2;
  bool bVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((int)param_1[1] != (int)param_2[1]) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0xd1);
    uVar2 = FUN_180193d70(uVar2,"Unsupported: type mismatch");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
  }
  iVar1 = FUN_1801ae950(param_1);
  switch(iVar1 + -1) {
  case 0:
  case 2:
    bVar3 = (int)*param_1 == (int)*param_2;
    break;
  case 1:
  case 3:
    bVar3 = *param_1 == *param_2;
    break;
  case 4:
  case 5:
  case 7:
  case 9:
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0xd8);
    uVar2 = FUN_180193d70(uVar2,"Unsupported");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
  default:
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0xe7);
    uVar2 = FUN_180193d70(uVar2,"Can\'t get here.");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
    bVar3 = false;
    break;
  case 6:
    bVar3 = (char)*param_1 == (char)*param_2;
    break;
  case 8:
    iVar1 = FUN_180020a60(*param_1,*param_2);
    bVar3 = iVar1 == 0;
  }
  return bVar3;
}

