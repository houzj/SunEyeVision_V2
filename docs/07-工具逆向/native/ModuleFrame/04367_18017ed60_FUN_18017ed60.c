
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017ed60(longlong *param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  uint *puVar2;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  undefined8 local_78;
  uint local_70;
  uint uStack_6c;
  uint uStack_68;
  uint uStack_64;
  undefined8 local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (*(longlong *)(param_2 + 0x28) == 0) {
    uVar1 = FUN_1801c6f60();
    *(undefined8 *)(param_2 + 0x28) = uVar1;
  }
  uVar1 = *(undefined8 *)(param_3 + 0x20);
  local_88 = (ulonglong)local_88._4_4_ << 0x20;
  FUN_180187180(param_1,&local_70,uVar1,*(undefined8 *)(param_2 + 8));
  if (local_70 == 0) {
    if (*(char *)(*param_1 + 0x29) != '\0') {
      puVar2 = (uint *)FUN_180187750(param_1,&local_70,uVar1,0);
      local_70 = *puVar2;
      uStack_6c = puVar2[1];
      uStack_68 = puVar2[2];
      uStack_64 = puVar2[3];
      if (local_70 != 0) goto LAB_18017ee1c;
    }
    local_88 = *(ulonglong *)(param_3 + 0x20);
    FUN_180176b10(param_1,*(undefined8 *)(param_2 + 8),param_3,5);
  }
  else {
LAB_18017ee1c:
    if (local_70 == 1) {
      *(ulonglong *)(param_2 + 0x18) = CONCAT44(uStack_64,uStack_68);
    }
    else {
      uVar1 = FUN_18016e4c0(local_50,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x20));
      local_88 = FUN_18001f730(&local_70,uVar1,"\" is not a message type.");
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,5);
      if (0xf < local_58) {
        operator_delete((void *)CONCAT44(uStack_6c,local_70));
      }
      local_58 = 0xf;
      local_60 = 0;
      local_70 = local_70 & 0xffffff00;
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  uVar1 = *(undefined8 *)(param_3 + 0x28);
  local_88 = local_88 & 0xffffffff00000000;
  FUN_180187180(param_1,&local_70,uVar1,*(undefined8 *)(param_2 + 8));
  if (local_70 == 0) {
    if (*(char *)(*param_1 + 0x29) != '\0') {
      puVar2 = (uint *)FUN_180187750(param_1,&local_70,uVar1,0);
      local_70 = *puVar2;
      uStack_6c = puVar2[1];
      uStack_68 = puVar2[2];
      uStack_64 = puVar2[3];
      if (local_70 != 0) goto LAB_18017ef0f;
    }
    local_88 = *(undefined8 *)(param_3 + 0x28);
    FUN_180176b10(param_1,*(undefined8 *)(param_2 + 8),param_3,6);
  }
  else {
LAB_18017ef0f:
    if (local_70 == 1) {
      *(ulonglong *)(param_2 + 0x20) = CONCAT44(uStack_64,uStack_68);
    }
    else {
      uVar1 = FUN_18016e4c0(local_50,&DAT_18020ca24,*(undefined8 *)(param_3 + 0x28));
      local_88 = FUN_18001f730(&local_70,uVar1,"\" is not a message type.");
      FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,6);
      if (0xf < local_58) {
        operator_delete((void *)CONCAT44(uStack_6c,local_70));
      }
      local_58 = 0xf;
      local_60 = 0;
      local_70 = local_70 & 0xffffff00;
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  return;
}

