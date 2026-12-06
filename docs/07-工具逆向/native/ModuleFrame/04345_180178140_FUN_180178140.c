
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180178140(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  undefined1 auStack_88 [32];
  char *local_68;
  undefined4 *local_60;
  undefined4 local_58 [2];
  undefined8 *puStack_50;
  undefined4 local_48;
  ulonglong local_40;
  
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_48 = 0;
  if (param_3 == 0) {
    uVar2 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar2 = *(undefined8 *)(param_3 + 8);
  }
  lVar1 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar2);
  if (*(longlong *)(lVar1 + 0x10) != 0) {
    FUN_18003b480(lVar1,1,0x2e);
  }
  FUN_18001f7a0(lVar1,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),lVar1,param_2);
  uVar2 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[1] = lVar1;
  *param_4 = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x58);
  param_4[3] = param_3;
  param_4[2] = uVar2;
  *(undefined2 *)(param_4 + 5) = 0;
  if (*(int *)(param_2 + 0x28) == 0) {
    local_68 = "Enums must contain at least one value.";
    FUN_1801765a0(param_1,lVar1,param_2,0);
  }
  *(undefined4 *)((longlong)param_4 + 0x2c) = *(undefined4 *)(param_2 + 0x28);
  uVar2 = FUN_180177d50(*(undefined8 *)(param_1 + 8),*(int *)(param_2 + 0x28) * 0x28);
  iVar3 = 0;
  param_4[6] = uVar2;
  if (0 < *(int *)(param_2 + 0x28)) {
    lVar1 = 0;
    do {
      FUN_180178310(param_1,*(undefined8 *)(lVar1 + 8 + *(longlong *)(param_2 + 0x30)),param_4,
                    param_4[6] + (longlong)iVar3 * 0x28);
      iVar3 = iVar3 + 1;
      lVar1 = lVar1 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x28));
  }
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[4] = 0;
  }
  else {
    lVar1 = *(longlong *)(param_2 + 0x38);
    if (lVar1 == 0) {
      lVar1 = *(longlong *)(DAT_1802b1690 + 0x38);
    }
    local_68 = (char *)param_4;
    FUN_18016f260(param_1,param_4[1],param_4[1],lVar1);
  }
  local_60 = local_58;
  local_58[0] = 4;
  local_68 = (char *)param_2;
  puStack_50 = param_4;
  FUN_180177400(param_1,param_4[1],param_3,*param_4);
  return;
}

