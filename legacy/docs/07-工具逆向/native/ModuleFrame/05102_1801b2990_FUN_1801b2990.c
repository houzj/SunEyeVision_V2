
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801b2990(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined4 *local_50;
  undefined4 local_48;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar2 = 0;
  local_48 = 0;
  uVar3 = uVar2;
  uVar5 = uVar2;
  local_58 = param_1;
  local_50 = param_3;
  if (0 < *(int *)(param_2 + 0x58)) {
    do {
      local_38 = *local_50;
      uStack_34 = local_50[1];
      uStack_30 = local_50[2];
      uStack_2c = local_50[3];
      cVar1 = FUN_1801b2990(local_58,*(undefined8 *)(*(longlong *)(param_2 + 0x60) + 8 + uVar3),
                            &local_38);
      if (cVar1 == '\0') {
        return 0;
      }
      uVar4 = (int)uVar5 + 1;
      uVar3 = uVar3 + 8;
      uVar5 = (ulonglong)uVar4;
    } while ((int)uVar4 < *(int *)(param_2 + 0x58));
  }
  uVar3 = uVar2;
  if (0 < *(int *)(param_2 + 0x40)) {
    do {
      local_38 = *local_50;
      uStack_34 = local_50[1];
      uStack_30 = local_50[2];
      uStack_2c = local_50[3];
      cVar1 = FUN_1801b2320(local_58,*(undefined8 *)(uVar3 + 8 + *(longlong *)(param_2 + 0x48)),
                            &local_38);
      if (cVar1 == '\0') {
        return 0;
      }
      uVar4 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar4;
      uVar3 = uVar3 + 8;
    } while ((int)uVar4 < *(int *)(param_2 + 0x40));
  }
  return 1;
}

