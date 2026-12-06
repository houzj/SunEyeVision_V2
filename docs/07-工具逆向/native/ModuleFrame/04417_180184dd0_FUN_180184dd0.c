
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180184dd0(longlong param_1,undefined8 param_2,undefined4 *param_3)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  lVar5 = 0;
  local_64 = 0;
  if (param_3 == (undefined4 *)0x0) {
    local_68[0] = 0;
    uVar2 = FUN_180193b80(local_58,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/stubs/logging.h",0xa6
                         );
    uVar2 = FUN_180193d70(uVar2,"\'out_location\' must not be NULL");
    FUN_180193ca0(local_68,uVar2);
    FUN_180193c40(local_58);
  }
  if (((*(longlong *)(param_1 + 0xa0) != 0) &&
      (lVar3 = FUN_180184f70(*(undefined8 *)(param_1 + 0x98),param_2), lVar3 != 0)) &&
     (*(int *)(lVar3 + 0x30) - 3U < 2)) {
    *param_3 = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 8);
    param_3[2] = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 0xc);
    lVar4 = 2;
    if (*(int *)(lVar3 + 0x30) == 3) {
      lVar4 = lVar5;
    }
    param_3[1] = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 8 + lVar4 * 4);
    param_3[3] = *(undefined4 *)
                  (*(longlong *)(lVar3 + 0x38) + 4 + (longlong)*(int *)(lVar3 + 0x30) * 4);
    if (param_3 + 4 != *(undefined4 **)(lVar3 + 0x48)) {
      FUN_180006470(param_3 + 4,*(undefined4 **)(lVar3 + 0x48),0,0xffffffffffffffff);
    }
    if (param_3 + 0xc != *(undefined4 **)(lVar3 + 0x50)) {
      FUN_180006470(param_3 + 0xc,*(undefined4 **)(lVar3 + 0x50),0,0xffffffffffffffff);
    }
    lVar4 = *(longlong *)(lVar3 + 0x68) + 8;
    if (*(longlong *)(lVar3 + 0x68) == 0) {
      lVar4 = lVar5;
    }
    iVar1 = *(int *)(lVar3 + 0x60);
    if (*(longlong *)(lVar3 + 0x68) != 0) {
      lVar5 = *(longlong *)(lVar3 + 0x68) + 8;
    }
    FUN_180190230(param_3 + 0x14);
    FUN_1801704d0(param_3 + 0x14,lVar5,lVar4 + (longlong)iVar1 * 8,local_68[0]);
    return 1;
  }
  return 0;
}

