
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801e0ea0(longlong *param_1,int param_2)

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
                          0x303);
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,1);
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: iter != extensions_.end(): ");
    uVar3 = FUN_180193d70(uVar3,"Index out-of-bounds (field is empty).");
    FUN_180193ca0(local_68,uVar3);
    FUN_180193c40(local_50);
  }
  switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)*(byte *)(puVar5 + 6) * 4)) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    *(int *)puVar5[5] = *(int *)puVar5[5] + -1;
    break;
  case 9:
    FUN_18016b220(puVar5[5]);
    break;
  case 10:
    FUN_1801e0e70(puVar5[5]);
  }
  return;
}

