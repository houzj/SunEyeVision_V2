
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019f200(int param_1,undefined8 *param_2,longlong param_3)

{
  ulonglong *puVar1;
  byte *pbVar2;
  undefined8 uVar3;
  int iVar4;
  byte *pbVar5;
  ulonglong uVar6;
  uint uVar7;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64 = 0;
  uVar7 = param_1 * 8 | 2;
  uVar6 = (ulonglong)uVar7;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
  }
  else {
    pbVar2 = *(byte **)(param_3 + 8);
    pbVar5 = pbVar2;
    while (0x7f < uVar7) {
      *pbVar5 = (byte)uVar6 | 0x80;
      uVar6 = uVar6 >> 7;
      pbVar5 = pbVar5 + 1;
      uVar7 = (uint)uVar6;
    }
    *pbVar5 = (byte)uVar6;
    iVar4 = ((int)pbVar5 + 1) - (int)pbVar2;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  if (0x7fffffff < (ulonglong)param_2[2]) {
    local_68[0] = 0;
    uVar3 = FUN_180193b80(local_58,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\wire_format_lite.cc"
                          ,0x1a8);
    local_64 = 1;
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: (value.size()) <= (kint32max): ");
    FUN_180193ca0(local_68,uVar3);
    FUN_180193c40(local_58);
  }
  uVar6 = param_2[2];
  uVar7 = (uint)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,uVar6 & 0xffffffff);
  }
  else {
    pbVar2 = *(byte **)(param_3 + 8);
    pbVar5 = pbVar2;
    while (0x7f < uVar7) {
      *pbVar5 = (byte)uVar6 | 0x80;
      uVar6 = uVar6 >> 7 & 0x1ffffff;
      pbVar5 = pbVar5 + 1;
      uVar7 = (uint)uVar6;
    }
    *pbVar5 = (byte)uVar6;
    iVar4 = ((int)pbVar5 - (int)pbVar2) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  puVar1 = param_2 + 2;
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  if (*(char *)(param_3 + 0x19) == '\0') {
    FUN_1801a71c0(param_3,param_2,*puVar1 & 0xffffffff);
  }
  else {
    FUN_1801a7070();
  }
  return;
}

