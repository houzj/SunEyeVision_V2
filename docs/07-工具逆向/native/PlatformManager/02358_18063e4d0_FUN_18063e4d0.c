
void FUN_18063e4d0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = GetCurrentProcessId();
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180646bb0(uVar2,param_4);
  }
  else {
    iVar1 = 0x1f;
    if ((uVar2 | 1) != 0) {
      for (; (uVar2 | 1) >> iVar1 == 0; iVar1 = iVar1 + -1) {
      }
    }
    uVar3 = (uint)((iVar1 + 1) * 0x4d1) >> 0xc;
    FUN_18063d0a0(auStack_30,
                  (uVar3 - (uVar2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar3 * 4))) + 1,
                  (longlong *)(param_1 + 8),param_4,uVar4);
    FUN_180646bb0(uVar2,param_4);
    if ((lStack_20 != 0) && (lStack_18 != 0)) {
      FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
    }
  }
  return;
}

