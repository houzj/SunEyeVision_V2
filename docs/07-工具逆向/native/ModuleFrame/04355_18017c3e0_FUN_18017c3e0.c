
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017c3e0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  undefined1 auStack_78 [32];
  undefined8 *local_58;
  undefined4 *local_50;
  undefined4 local_48 [2];
  undefined8 *puStack_40;
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_38 = 0;
  lVar1 = FUN_180177f80(*(undefined8 *)(param_1 + 8),
                        *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8));
  if (*(longlong *)(lVar1 + 0x10) != 0) {
    FUN_18003b480(lVar1,1,0x2e);
  }
  FUN_18001f7a0(lVar1,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),lVar1,param_2);
  uVar2 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[1] = lVar1;
  *param_4 = uVar2;
  param_4[2] = *(undefined8 *)(param_1 + 0x58);
  *(undefined4 *)(param_4 + 4) = *(undefined4 *)(param_2 + 0x28);
  uVar2 = FUN_180177d50(*(undefined8 *)(param_1 + 8),*(int *)(param_2 + 0x28) * 0x38);
  iVar3 = 0;
  param_4[5] = uVar2;
  if (0 < *(int *)(param_2 + 0x28)) {
    lVar1 = 0;
    do {
      FUN_18017c070(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + lVar1),param_4,
                    (longlong)iVar3 * 0x38 + param_4[5]);
      iVar3 = iVar3 + 1;
      lVar1 = lVar1 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x28));
  }
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[3] = 0;
  }
  else {
    lVar1 = *(longlong *)(param_2 + 0x38);
    if (lVar1 == 0) {
      lVar1 = *(longlong *)(DAT_1802b16d8 + 0x38);
    }
    local_58 = param_4;
    FUN_18016faa0(param_1,param_4[1],param_4[1],lVar1);
  }
  local_50 = local_48;
  local_48[0] = 6;
  local_58 = (undefined8 *)param_2;
  puStack_40 = param_4;
  FUN_180177400(param_1,param_4[1],0,*param_4);
  return;
}

