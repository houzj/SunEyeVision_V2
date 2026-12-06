
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_18000be20(longlong param_1,undefined8 param_2,byte *param_3)

{
  int iVar1;
  longlong *plVar2;
  byte *pbVar3;
  byte bVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  local_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (byte *)FUN_1800076d0(1,*(undefined4 *)(param_1 + 0x18));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    param_3 = (byte *)FUN_1800076d0(2,*(undefined4 *)(param_1 + 0x1c),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0x20);
    *param_3 = 0x1a;
    uVar6 = *(uint *)((longlong)plVar2 + 0x14);
    while( true ) {
      param_3 = param_3 + 1;
      bVar4 = (byte)uVar6;
      if (uVar6 < 0x80) break;
      uVar6 = uVar6 >> 7;
      *param_3 = bVar4 | 0x80;
    }
    *param_3 = bVar4;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0x28);
    *param_3 = 0x22;
    uVar6 = *(uint *)((longlong)plVar2 + 0x14);
    while( true ) {
      param_3 = param_3 + 1;
      bVar4 = (byte)uVar6;
      if (uVar6 < 0x80) break;
      uVar6 = uVar6 >> 7;
      *param_3 = bVar4 | 0x80;
    }
    *param_3 = bVar4;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0x30);
    *param_3 = 0x2a;
    uVar6 = *(uint *)((longlong)plVar2 + 0x14);
    while( true ) {
      param_3 = param_3 + 1;
      bVar4 = (byte)uVar6;
      if (uVar6 < 0x80) break;
      uVar6 = uVar6 >> 7;
      *param_3 = bVar4 | 0x80;
    }
    *param_3 = bVar4;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 1);
  }
  uVar6 = *(uint *)(param_1 + 0x40);
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x32;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar6);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0x50);
    *param_3 = 0x3a;
    uVar7 = *(uint *)((longlong)plVar2 + 0x14);
    while( true ) {
      pbVar3 = param_3 + 1;
      bVar4 = (byte)uVar7;
      if (uVar7 < 0x80) break;
      uVar7 = uVar7 >> 7;
      *pbVar3 = bVar4 | 0x80;
      param_3 = pbVar3;
    }
    *pbVar3 = bVar4;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    iVar1 = *(int *)(param_1 + 0x58);
    *param_3 = 0x40;
    uVar7 = iVar1 >> 0x1f ^ iVar1 * 2;
    while( true ) {
      pbVar3 = param_3 + 1;
      bVar4 = (byte)uVar7;
      if (uVar7 < 0x80) break;
      uVar7 = uVar7 >> 7;
      *pbVar3 = bVar4 | 0x80;
      param_3 = pbVar3;
    }
    *pbVar3 = bVar4;
    param_3 = param_3 + 2;
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

