
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801a8c00(undefined8 param_1,undefined8 param_2)

{
  byte bVar1;
  undefined4 uVar2;
  uint uVar3;
  longlong lVar4;
  ldiv_t lVar5;
  undefined8 uVar6;
  int iVar7;
  undefined1 auStack_88 [32];
  undefined1 local_68 [8];
  int local_60;
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  uVar2 = FUN_1801ae950(param_2);
  switch(uVar2) {
  case 1:
    uVar3 = FUN_1801a9cd0(param_2);
    break;
  case 2:
    uVar3 = FUN_1801a9f30(param_2);
    break;
  case 3:
    uVar3 = FUN_1801aa5e0(param_2);
    break;
  case 4:
    uVar3 = FUN_1801aa840(param_2);
    break;
  case 5:
  case 6:
  case 8:
  case 10:
    local_68[0] = 0;
    uVar6 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0x6b4);
    uVar6 = FUN_180193d70(uVar6,"Unsupported");
    FUN_180193ca0(local_68,uVar6);
    FUN_180193c40(local_48);
  default:
    local_68[0] = 0;
    uVar6 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0x6c3);
    uVar6 = FUN_180193d70(uVar6,"Can\'t get here.");
    FUN_180193ca0(local_68,uVar6);
    FUN_180193c40(local_48);
    return 0;
  case 7:
    bVar1 = FUN_1801a96e0(param_2);
    uVar3 = (uint)bVar1;
    break;
  case 9:
    uVar6 = FUN_1801aa380(param_2);
    lVar4 = FUN_1801761b0(local_58,uVar6);
    return lVar4;
  }
  lVar5 = ldiv((uVar3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
  local_60 = lVar5.quot;
  iVar7 = lVar5.rem * 0x41a7 + local_60 * -0xb14;
  if (iVar7 < 0) {
    iVar7 = iVar7 + 0x7fffffff;
  }
  return (longlong)iVar7;
}

