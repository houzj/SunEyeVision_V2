
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801e0d40(longlong *param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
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
  puVar7 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar7 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar7[2];
      puVar7 = local_60;
    }
    else {
      puVar6 = (undefined8 *)*puVar7;
    }
    local_60 = puVar7;
    puVar7 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((local_60 == puVar2) || (param_2 < *(int *)(local_60 + 4))) {
    local_60 = puVar2;
  }
  puVar7 = local_60;
  if (local_60 == puVar2) {
    local_68[0] = 0;
    uVar5 = FUN_180193b80(local_50,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x32c);
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,1);
    uVar5 = FUN_180193d70(uVar5,"CHECK failed: iter != extensions_.end(): ");
    uVar5 = FUN_180193d70(uVar5,"Index out-of-bounds (field is empty).");
    FUN_180193ca0(local_68,uVar5);
    FUN_180193c40(local_50);
  }
  lVar3 = puVar7[5];
  *(int *)(lVar3 + 8) = *(int *)(lVar3 + 8) + -1;
  piVar4 = *(int **)(lVar3 + 0x10);
  uVar5 = *(undefined8 *)(piVar4 + (longlong)*(int *)(lVar3 + 8) * 2 + 2);
  *piVar4 = *piVar4 + -1;
  piVar4 = *(int **)(lVar3 + 0x10);
  if (*(int *)(lVar3 + 8) < *piVar4) {
    *(undefined8 *)(piVar4 + (longlong)*(int *)(lVar3 + 8) * 2 + 2) =
         *(undefined8 *)(piVar4 + (longlong)*piVar4 * 2 + 2);
  }
  return uVar5;
}

