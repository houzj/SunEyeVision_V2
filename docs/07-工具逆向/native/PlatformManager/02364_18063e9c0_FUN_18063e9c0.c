
void FUN_18063e9c0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  uint uVar2;
  int iVar3;
  uint uVar4;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  uVar2 = *(uint *)(param_2 + 0x40);
  if (uVar2 != 0) {
    plVar1 = (longlong *)(param_1 + 8);
    if (*plVar1 == 0) {
      FUN_180646770(uVar2,param_4,plVar1,param_4,0xfffffffffffffffe);
    }
    else {
      iVar3 = 0x1f;
      if ((uVar2 | 1) != 0) {
        for (; (uVar2 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
        }
      }
      uVar4 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
      FUN_18063d0a0(auStack_30,
                    (uVar4 - (uVar2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar4 * 4))) + 1,plVar1,
                    param_4);
      FUN_180646770(*(undefined4 *)(param_2 + 0x40),param_4);
      if ((lStack_20 != 0) && (lStack_18 != 0)) {
        FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
      }
    }
  }
  return;
}

