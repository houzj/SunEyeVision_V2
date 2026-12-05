
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801e2660(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 auStack_88 [32];
  undefined1 local_68 [8];
  undefined8 *local_60;
  undefined8 local_58;
  undefined1 local_50 [56];
  ulonglong local_18;
  
  local_58 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_60 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = local_60;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    local_60 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_60 == puVar2) || (param_2 < *(int *)(local_60 + 4))) {
    local_60 = puVar2;
  }
  puVar5 = local_60;
  if (local_60 == puVar2) {
    local_68[0] = 0;
    uVar3 = FUN_180193b80(local_50,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x147);
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,1);
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: iter != extensions_.end(): ");
    uVar3 = FUN_180193d70(uVar3,"Index out-of-bounds (field is empty).");
    FUN_180193ca0(local_68,uVar3);
    FUN_180193c40(local_50);
  }
  *(undefined8 *)(*(longlong *)(puVar5[5] + 8) + 8 + (longlong)param_3 * 8) = param_4;
  return;
}

