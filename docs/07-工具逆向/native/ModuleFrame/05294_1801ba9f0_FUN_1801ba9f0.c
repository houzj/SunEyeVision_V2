
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801ba9f0(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  byte bVar4;
  uint uVar5;
  uint uVar6;
  byte *pbVar7;
  undefined1 auStack_48 [32];
  byte *local_28;
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  local_18 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    param_3 = (byte *)FUN_1800076d0(1,*(undefined4 *)(param_1 + 0x30));
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    param_3 = (byte *)FUN_1801c6db0(2,*(undefined1 *)(param_1 + 0x50));
  }
  if ((*(uint *)(param_1 + 0x28) >> 4 & 1) != 0) {
    param_3 = (byte *)FUN_1801c6db0(3,*(undefined1 *)(param_1 + 0x52));
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    param_3 = (byte *)FUN_1801c6db0(5,*(undefined1 *)(param_1 + 0x51));
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    param_3 = (byte *)FUN_1800076d0(6,*(undefined4 *)(param_1 + 0x34));
  }
  if ((*(uint *)(param_1 + 0x28) >> 5 & 1) != 0) {
    param_3 = (byte *)FUN_1801c6db0(10,*(undefined1 *)(param_1 + 0x53));
  }
  uVar1 = *(uint *)(param_1 + 0x40);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar6 * 8);
      uVar5 = 0x1f3a;
      do {
        pbVar7 = param_3;
        bVar4 = (byte)uVar5;
        uVar5 = uVar5 >> 7;
        *pbVar7 = bVar4 | 0x80;
        param_3 = pbVar7 + 1;
      } while (0x7f < uVar5);
      pbVar7[1] = (byte)uVar5;
      pbVar7 = pbVar7 + 2;
      for (uVar5 = *(uint *)((longlong)plVar2 + 0x14); 0x7f < uVar5; uVar5 = uVar5 >> 7) {
        *pbVar7 = (byte)uVar5 | 0x80;
        pbVar7 = pbVar7 + 1;
      }
      *pbVar7 = (byte)uVar5;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,pbVar7 + 1);
      uVar6 = uVar6 + 1;
    } while (uVar6 < uVar1);
  }
  local_28 = param_3;
  uVar3 = FUN_1801db320(param_1 + 8,1000,0x20000000,0);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1801a2420(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,uVar3);
  }
  return;
}

