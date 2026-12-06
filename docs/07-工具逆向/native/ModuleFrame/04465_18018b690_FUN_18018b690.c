
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018b690(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined1 auStack_d8 [32];
  char *local_b8;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_a8 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (*(char *)(param_2 + 0x44) != '\0') {
    cVar2 = FUN_180178080(*(undefined8 *)(*(longlong *)(param_2 + 0x50) + 8));
    if (cVar2 == '\0') {
      local_b8 = "Extensions in proto3 are only allowed for defining options.";
      FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
    }
  }
  if (*(int *)(param_2 + 0x40) == 2) {
    local_b8 = "Required fields are not allowed in proto3.";
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
  }
  if (*(char *)(param_2 + 0x80) != '\0') {
    local_b8 = "Explicit default values are not allowed in proto3.";
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
  }
  if (((*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 8) &&
      (lVar1 = *(longlong *)(param_2 + 0x70), lVar1 != 0)) &&
     (*(int *)(*(longlong *)(lVar1 + 0x10) + 0x7c) != 3)) {
    uVar3 = FUN_18016e4c0(local_40,"Enum type \"",*(undefined8 *)(lVar1 + 8));
    uVar3 = FUN_18001f730(&local_80,uVar3,"\" is not a proto3 enum, but is used in \"");
    uVar3 = FUN_18016e480(&local_a0,uVar3,*(undefined8 *)(*(longlong *)(param_2 + 0x50) + 8));
    local_b8 = (char *)FUN_18001f730(&local_60,uVar3,"\" which is a proto3 message type.");
    FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    if (0xf < local_88) {
      operator_delete((void *)CONCAT71(uStack_9f,local_a0));
    }
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80 = 0;
    if (0xf < local_28) {
      operator_delete(local_40[0]);
    }
  }
  if (*(int *)(param_2 + 0x3c) == 10) {
    local_b8 = "Groups are not supported in proto3 syntax.";
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
  }
  return;
}

