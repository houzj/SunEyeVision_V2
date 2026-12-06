
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a3f30(longlong *param_1,undefined8 *param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined1 auStack_88 [32];
  undefined1 local_68 [8];
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  uVar3 = param_2[2];
  iVar1 = (**(code **)(*param_1 + 0x58))();
  if (iVar1 < 0) {
    local_68[0] = 0;
    uVar3 = FUN_180193b80(local_58,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc",
                          0x126);
    uVar3 = FUN_180193d70(uVar3,"Error computing ByteSize (possible overflow?).");
    FUN_180193ca0(local_68,uVar3);
    FUN_180193c40(local_58);
    uVar3 = 0;
  }
  else {
    uVar6 = (ulonglong)((int)uVar3 + iVar1);
    if ((ulonglong)param_2[2] < uVar6) {
      FUN_18003b480(param_2,uVar6 - param_2[2],0);
    }
    else {
      param_2[2] = uVar6;
      puVar4 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar4 = (undefined8 *)*param_2;
      }
      *(undefined1 *)((longlong)puVar4 + uVar6) = 0;
    }
    if (param_2[2] == 0) {
      param_2 = (undefined8 *)0x0;
    }
    else if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    lVar7 = (longlong)(int)uVar3 + (longlong)param_2;
    lVar5 = (**(code **)(*param_1 + 0x68))(param_1,lVar7);
    if (lVar5 - lVar7 != (longlong)iVar1) {
      uVar2 = (**(code **)(*param_1 + 0x58))(param_1);
      FUN_1801a4090(iVar1,uVar2,(int)lVar5 - (int)lVar7,param_1);
    }
    uVar3 = 1;
  }
  return uVar3;
}

