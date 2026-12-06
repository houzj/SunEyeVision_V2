
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801e2400(longlong *param_1,int param_2,int param_3,undefined4 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 *local_70;
  undefined8 local_68;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_68 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_70 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = local_70;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    local_70 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_70 == puVar2) || (param_2 < *(int *)(local_70 + 4))) {
    local_70 = puVar2;
  }
  puVar5 = local_70;
  if (local_70 == puVar2) {
    local_78[0] = 0;
    uVar3 = FUN_180193b80(local_60,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x14a);
    local_70 = (undefined8 *)CONCAT44(local_70._4_4_,1);
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: iter != extensions_.end(): ");
    uVar3 = FUN_180193d70(uVar3,"Index out-of-bounds (field is empty).");
    FUN_180193ca0(local_78,uVar3);
    FUN_180193c40(local_60);
  }
  *(undefined4 *)(*(longlong *)(puVar5[5] + 8) + 8 + (longlong)param_3 * 4) = param_4;
  return;
}

