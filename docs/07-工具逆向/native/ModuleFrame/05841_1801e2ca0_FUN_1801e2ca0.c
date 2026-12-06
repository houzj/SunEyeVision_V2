
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801e2ca0(longlong *param_1,int param_2,int param_3,int param_4)

{
  char cVar1;
  undefined1 uVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 *local_70;
  undefined8 local_68;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_68 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  lVar7 = (longlong)param_4;
  lVar8 = (longlong)param_3;
  puVar4 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
  local_70 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar10[2];
      puVar10 = local_70;
    }
    else {
      puVar6 = (undefined8 *)*puVar10;
    }
    local_70 = puVar10;
    puVar10 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((local_70 == puVar4) || (param_2 < *(int *)(local_70 + 4))) {
    local_70 = puVar4;
  }
  puVar10 = local_70;
  if (local_70 == puVar4) {
    local_78[0] = 0;
    uVar5 = FUN_180193b80(local_60,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x336);
    local_70 = (undefined8 *)CONCAT44(local_70._4_4_,1);
    uVar5 = FUN_180193d70(uVar5,"CHECK failed: iter != extensions_.end(): ");
    uVar5 = FUN_180193d70(uVar5,"Index out-of-bounds (field is empty).");
    FUN_180193ca0(local_78,uVar5);
    FUN_180193c40(local_60);
  }
  switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)*(byte *)(puVar10 + 6) * 4)) {
  case 1:
  case 3:
  case 8:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar3 = *(undefined4 *)(lVar9 + 8 + lVar8 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar8 * 4) = *(undefined4 *)(lVar9 + 8 + lVar7 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar7 * 4) = uVar3;
    break;
  case 2:
  case 4:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    goto LAB_1801e2e48;
  case 5:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar5 = *(undefined8 *)(lVar9 + 8 + lVar8 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar8 * 8) = *(undefined8 *)(lVar9 + 8 + lVar7 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar7 * 8) = uVar5;
    break;
  case 6:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar3 = *(undefined4 *)(lVar9 + 8 + lVar8 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar8 * 4) = *(undefined4 *)(lVar9 + 8 + lVar7 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar7 * 4) = uVar3;
    break;
  case 7:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar2 = *(undefined1 *)(lVar8 + 8 + lVar9);
    *(undefined1 *)(lVar8 + 8 + lVar9) = *(undefined1 *)(lVar7 + 8 + lVar9);
    *(undefined1 *)(lVar7 + 8 + lVar9) = uVar2;
    break;
  case 9:
  case 10:
    lVar9 = *(longlong *)(puVar10[5] + 0x10);
LAB_1801e2e48:
    uVar5 = *(undefined8 *)(lVar9 + 8 + lVar8 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar8 * 8) = *(undefined8 *)(lVar9 + 8 + lVar7 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar7 * 8) = uVar5;
  }
  return;
}

