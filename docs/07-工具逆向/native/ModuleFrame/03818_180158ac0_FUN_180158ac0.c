
void FUN_180158ac0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  uint uVar2;
  int iVar3;
  uint uVar4;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  uVar2 = *(uint *)(param_2 + 0x40);
  if (uVar2 != 0) {
    plVar1 = (longlong *)(param_1 + 8);
    if (*plVar1 == 0) {
      FUN_180155420(uVar2,param_4,plVar1,param_4,0xfffffffffffffffe);
    }
    else {
      iVar3 = 0x1f;
      if ((uVar2 | 1) != 0) {
        for (; (uVar2 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
        }
      }
      uVar4 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
      FUN_180158cf0(local_30,(uVar4 - (uVar2 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar4 * 4))) +
                             1,plVar1,param_4);
      FUN_180155420(*(undefined4 *)(param_2 + 0x40),param_4);
      if ((local_20 != 0) && (local_18 != 0)) {
        FUN_180159fb0(local_28,local_18,local_18 + local_20);
      }
    }
  }
  return;
}

