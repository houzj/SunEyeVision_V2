
void FUN_180158510(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  DWORD DVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  uVar4 = 0xfffffffffffffffe;
  DVar2 = GetCurrentProcessId();
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180158480(DVar2,param_4);
  }
  else {
    iVar1 = 0x1f;
    if ((DVar2 | 1) != 0) {
      for (; (DVar2 | 1) >> iVar1 == 0; iVar1 = iVar1 + -1) {
      }
    }
    uVar3 = (uint)((iVar1 + 1) * 0x4d1) >> 0xc;
    FUN_180158cf0(local_30,(uVar3 - (DVar2 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar3 * 4))) + 1,
                  (longlong *)(param_1 + 8),param_4,uVar4);
    FUN_180158480(DVar2,param_4);
    if ((local_20 != 0) && (local_18 != 0)) {
      FUN_180159fb0(local_28,local_18,local_18 + local_20);
    }
  }
  return;
}

