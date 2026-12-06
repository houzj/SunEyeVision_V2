
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014c684(longlong *param_1)

{
  longlong lVar1;
  ushort uVar2;
  int iVar3;
  uint uVar4;
  undefined4 uVar5;
  bool bVar6;
  byte bVar7;
  undefined1 auStack_78 [32];
  undefined4 *puStack_58;
  undefined4 uStack_48;
  undefined4 uStack_44;
  uint auStack_40 [2];
  undefined8 uStack_38;
  uint auStack_30 [2];
  undefined8 uStack_28;
  uint auStack_20 [2];
  undefined8 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar1 = *param_1;
  bVar6 = (*(byte *)(lVar1 + 0x13c) & 1) != 0;
  if (bVar6) {
    uStack_38 = *(undefined8 *)(lVar1 + 0x48);
  }
  auStack_40[0] = (uint)bVar6;
  bVar6 = (*(byte *)(lVar1 + 0x13c) & 2) != 0;
  if (bVar6) {
    uStack_28 = *(undefined8 *)(lVar1 + 0x48);
    uStack_18 = *(undefined8 *)(lVar1 + 0x48);
  }
  auStack_20[0] = (uint)bVar6;
  auStack_30[0] = (uint)bVar6;
  uStack_44 = 0;
  puStack_58 = &uStack_48;
  uStack_48 = 0xb4;
  iVar3 = select(1,auStack_40,auStack_30,auStack_20);
  if (iVar3 == -1) {
    iVar3 = WSAGetLastError();
    if (iVar3 < 1) {
      uVar4 = WSAGetLastError();
    }
    else {
      uVar2 = WSAGetLastError();
      uVar4 = uVar2 | 0x80070000;
    }
    *(longlong *)(lVar1 + 0xb8) = (longlong)(int)uVar4;
  }
  else {
    bVar7 = 0;
    if ((0 < iVar3) && ((bVar7 = auStack_40[0] != 0, auStack_30[0] != 0 || (auStack_20[0] != 0)))) {
      bVar7 = bVar7 | 2;
    }
    param_1[4] = 0;
    param_1[5] = (ulonglong)bVar7;
  }
  iVar3 = PostQueuedCompletionStatus
                    (*(undefined8 *)(*(longlong *)(lVar1 + 0x10) + 0x40),0,0,param_1 + 4);
  if (iVar3 == 0) {
    uVar5 = GetLastError();
    FUN_180149034(uVar5,&UNK_1807c4808);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

