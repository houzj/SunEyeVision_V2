
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c45b0(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  ulonglong uVar3;
  uint uVar4;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  ulonglong uVar2;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar3 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  uVar4 = *(uint *)(param_1 + 0x28);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(2,*(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x58);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(3,*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x70);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(4,*(undefined8 *)(*(longlong *)(param_1 + 0x78) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x88);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(5,*(undefined8 *)(*(longlong *)(param_1 + 0x90) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x40);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(6,*(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    FUN_18019ed00(7,*(undefined8 *)(param_1 + 0xb0),param_2);
  }
  uVar4 = *(uint *)(param_1 + 0xa0);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(8,*(undefined8 *)(*(longlong *)(param_1 + 0xa8) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0xc0);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_18019ed00(9,*(undefined8 *)(*(longlong *)(param_1 + 200) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar2 = uVar3;
  if (0 < *(int *)(param_1 + 0xd8)) {
    do {
      FUN_18019f090(10,*(undefined8 *)(*(longlong *)(param_1 + 0xe0) + 8 + uVar3),param_2);
      uVar4 = (int)uVar2 + 1;
      uVar3 = uVar3 + 8;
      uVar2 = (ulonglong)uVar4;
    } while ((int)uVar4 < *(int *)(param_1 + 0xd8));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

