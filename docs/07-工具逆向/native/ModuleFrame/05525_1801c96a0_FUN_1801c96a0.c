
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c96a0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_98 [32];
  undefined1 local_78 [4];
  undefined4 local_74;
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  uVar8 = 0;
  local_74 = 0;
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x40);
  uVar9 = uVar8;
  if ((lVar2 != param_1) && (uVar9 = 0, lVar2 != 0)) {
    local_78[0] = 0;
    uVar4 = FUN_180193b80(local_68,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\dynamic_message.cc"
                          ,0x217);
    uVar9 = 1;
    local_74 = 1;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: is_prototype(): ");
    FUN_180193ca0(local_78,uVar4);
  }
  if (uVar9 != 0) {
    FUN_180193c40(local_68);
  }
  uVar4 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 0x18);
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x28);
  uVar9 = uVar8;
  uVar10 = uVar8;
  if (0 < *(int *)(lVar2 + 0x2c)) {
    do {
      lVar6 = *(longlong *)(lVar2 + 0x30) + uVar9;
      iVar1 = *(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x30) + uVar10);
      lVar3 = param_1;
      if (*(longlong *)(lVar6 + 0x58) != 0) {
        lVar3 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x48);
      }
      if ((*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar6 + 0x3c) * 4) == 10) &&
         (*(int *)(lVar6 + 0x40) != 3)) {
        uVar5 = FUN_1801c99f0(uVar4,*(undefined8 *)(lVar6 + 0x68));
        *(undefined8 *)(iVar1 + lVar3) = uVar5;
      }
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
      uVar9 = uVar9 + 0x90;
      uVar10 = uVar10 + 4;
    } while ((int)uVar7 < *(int *)(lVar2 + 0x2c));
  }
  iVar1 = *(int *)(*(longlong *)(param_1 + 8) + 0x14);
  if (iVar1 != -1) {
    *(undefined1 *)(iVar1 + param_1) = 1;
  }
  return;
}

