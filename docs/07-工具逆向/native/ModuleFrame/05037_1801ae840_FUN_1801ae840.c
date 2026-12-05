
ulonglong FUN_1801ae840(ulonglong *param_1)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  bool bVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined1 local_30 [40];
  
  uVar1 = param_1[1];
  uVar2 = *param_1;
  uVar5 = *(longlong *)(uVar1 + 8) - 1U & param_1[2];
  param_1[2] = uVar5;
  uVar3 = *(ulonglong *)(*(longlong *)(uVar1 + 0x20) + uVar5 * 8);
  if (uVar3 != uVar2) {
    if ((uVar3 != 0) && (uVar3 != *(ulonglong *)(*(longlong *)(uVar1 + 0x20) + (uVar5 ^ 1) * 8))) {
      for (uVar5 = *(ulonglong *)(uVar3 + 0x18); uVar5 != 0; uVar5 = *(ulonglong *)(uVar5 + 0x18)) {
        if (uVar5 == uVar2) goto LAB_1801ae876;
      }
    }
    lVar6 = FUN_1801a9560(uVar1,local_30,uVar2,uVar3,0);
    uVar1 = *(ulonglong *)(lVar6 + 0x10);
    uVar2 = *(ulonglong *)(lVar6 + 0x18);
    param_1[2] = uVar1;
    param_1[3] = uVar2;
    lVar6 = *(longlong *)(*(longlong *)(param_1[1] + 0x20) + uVar1 * 8);
    if ((lVar6 == 0) ||
       (bVar4 = true, lVar6 != *(longlong *)(*(longlong *)(param_1[1] + 0x20) + (uVar1 ^ 1) * 8))) {
      bVar4 = false;
    }
    return (ulonglong)!bVar4;
  }
LAB_1801ae876:
  return CONCAT71((int7)(uVar5 >> 8),1);
}

