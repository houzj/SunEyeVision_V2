
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180006f2c(undefined8 *param_1,int param_2)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  int iVar4;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [80];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  iVar4 = 0;
  lVar3 = 0;
  iVar1 = _UNK_180776cc0;
  while ((iVar1 < (int)(param_2 + (param_2 >> 0x1f & 7U)) >> 3 && (iVar1 != 0))) {
    lVar3 = lVar3 + 1;
    iVar4 = iVar4 + 1;
    iVar1 = *(int *)(&UNK_180776cc0 + lVar3 * 0x160);
  }
  lVar3 = (longlong)iVar4 * 0x160;
  iVar1 = *(int *)(&UNK_180776cc0 + lVar3);
  if ((iVar1 < 0x43) && (iVar1 != 0)) {
    FUN_180012f40(param_1,param_1 + 2,param_1 + 3,0);
    uVar2 = FUN_180008c98();
    param_1[1] = uVar2;
    FUN_180007294(param_1[2],&UNK_180776cd0 + lVar3);
    FUN_180007294(param_1[3],&UNK_180776d56 + lVar3);
    FUN_180007294(*(undefined8 *)param_1[1],&UNK_180776d99 + lVar3);
    FUN_180007294(*(undefined8 *)(param_1[1] + 8),&UNK_180776ddc + lVar3);
    (*pcRam00000001808535c8)(*(undefined8 *)(param_1[1] + 0x10),1);
    uVar2 = FUN_180008c98();
    param_1[4] = uVar2;
    FUN_180016420(auStack_88,iVar1);
    (*pcRam0000000180853630)(*param_1,auStack_88,iVar1);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

