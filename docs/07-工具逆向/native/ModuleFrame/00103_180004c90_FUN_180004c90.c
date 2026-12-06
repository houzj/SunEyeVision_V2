
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_180004c90(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  byte *pbVar4;
  byte bVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  local_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x20);
  uVar8 = 0;
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar8 * 8);
      *param_3 = 10;
      uVar6 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar4 = param_3 + 1;
        bVar5 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar4 = bVar5 | 0x80;
        param_3 = pbVar4;
      }
      *pbVar4 = bVar5;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar8 = uVar8 + 1;
    } while (uVar8 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x38);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x40) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x12;
      uVar8 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar4 = param_3 + 1;
        bVar5 = (byte)uVar8;
        if (uVar8 < 0x80) break;
        uVar8 = uVar8 >> 7;
        *pbVar4 = bVar5 | 0x80;
        param_3 = pbVar4;
      }
      *pbVar4 = bVar5;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x48);
    *param_3 = 0x1a;
    param_3 = (byte *)FUN_1801a7270(uVar3,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x50);
    *param_3 = 0x22;
    param_3 = (byte *)FUN_1801a7270(uVar3,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

