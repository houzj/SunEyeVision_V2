
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c4f30(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    FUN_18019f200(8,*(undefined8 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 5 & 1) != 0) {
    FUN_18019e8f0(9,*(undefined4 *)(param_1 + 0x44),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    FUN_18019e460(10,*(undefined1 *)(param_1 + 0x40),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 6 & 1) != 0) {
    FUN_18019f200(0xb,*(undefined8 *)(param_1 + 0x48),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 7 & 1) != 0) {
    FUN_18019e460(0x10,*(undefined1 *)(param_1 + 0x43),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 8 & 1) != 0) {
    FUN_18019e460(0x11,*(undefined1 *)(param_1 + 0x78),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 9 & 1) != 0) {
    FUN_18019e460(0x12,*(undefined1 *)(param_1 + 0x79),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    FUN_18019e460(0x14,*(undefined1 *)(param_1 + 0x41),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 10 & 1) != 0) {
    FUN_18019e460(0x17,*(undefined1 *)(param_1 + 0x7a),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 4 & 1) != 0) {
    FUN_18019e460(0x1b,*(undefined1 *)(param_1 + 0x42),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xb & 1) != 0) {
    FUN_18019e460(0x1f,*(undefined1 *)(param_1 + 0x7b),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xc & 1) != 0) {
    FUN_18019f200(0x24,*(undefined8 *)(param_1 + 0x50),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xd & 1) != 0) {
    FUN_18019f200(0x25,*(undefined8 *)(param_1 + 0x58),param_2);
  }
  uVar1 = *(uint *)(param_1 + 0x68);
  if (uVar1 != 0) {
    do {
      FUN_18019ed00(999,*(undefined8 *)
                         (*(longlong *)(param_1 + 0x70) + 8 + (longlong)(int)uVar2 * 8),param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  FUN_1801e1b10(param_1 + 8,1000,0x20000000,param_2);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,param_2);
  }
  return;
}

