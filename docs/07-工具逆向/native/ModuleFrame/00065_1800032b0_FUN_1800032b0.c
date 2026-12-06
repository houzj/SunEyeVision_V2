
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_1800032b0(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  byte bVar3;
  byte *pbVar4;
  uint uVar5;
  uint uVar6;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (byte *)FUN_180001db0(1,*(undefined4 *)(param_1 + 0x30));
  }
  uVar1 = *(uint *)(param_1 + 0x20);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar6 * 8);
      *param_3 = 0x12;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar4 = param_3 + 1;
        bVar3 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar4 = bVar3 | 0x80;
        param_3 = pbVar4;
      }
      *pbVar4 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = uVar6 + 1;
    } while (uVar6 < uVar1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

