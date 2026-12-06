
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000a760(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar4 = 0;
  local_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019f200(2,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  uVar3 = uVar4;
  uVar5 = uVar4;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      FUN_18019e590(3,*(undefined8 *)(uVar5 + 8 + *(longlong *)(param_1 + 0x38)),param_2);
      uVar1 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar1;
      uVar5 = uVar5 + 8;
    } while ((int)uVar1 < *(int *)(param_1 + 0x30));
  }
  lVar6 = 8;
  if (0 < *(int *)(param_1 + 0x40)) {
    lVar7 = 8;
    uVar3 = uVar4;
    do {
      FUN_18019ea50(4,*(undefined4 *)(lVar7 + *(longlong *)(param_1 + 0x48)),param_2);
      uVar1 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar1;
      lVar7 = lVar7 + 4;
    } while ((int)uVar1 < *(int *)(param_1 + 0x40));
  }
  uVar1 = *(uint *)(param_1 + 0x58);
  uVar3 = uVar4;
  if (uVar1 != 0) {
    do {
      FUN_18019ed00(5,*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
    } while (uVar2 < uVar1);
  }
  uVar3 = uVar4;
  if (0 < *(int *)(param_1 + 0x68)) {
    do {
      FUN_18019e8f0(6,*(undefined4 *)(lVar6 + *(longlong *)(param_1 + 0x70)),param_2);
      uVar1 = (int)uVar3 + 1;
      lVar6 = lVar6 + 4;
      uVar3 = (ulonglong)uVar1;
    } while ((int)uVar1 < *(int *)(param_1 + 0x68));
  }
  uVar3 = uVar4;
  if (0 < *(int *)(param_1 + 0x78)) {
    do {
      FUN_18019e870(7,*(undefined8 *)(*(longlong *)(param_1 + 0x80) + 8 + uVar4),param_2);
      uVar1 = (int)uVar3 + 1;
      uVar4 = uVar4 + 8;
      uVar3 = (ulonglong)uVar1;
    } while ((int)uVar1 < *(int *)(param_1 + 0x78));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

