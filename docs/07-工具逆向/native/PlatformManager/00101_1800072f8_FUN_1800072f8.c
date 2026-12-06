
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800072f8(char *param_1,uint param_2,undefined4 *param_3,uint *param_4)

{
  char cVar1;
  int iVar2;
  uint uVar3;
  longlong lVar4;
  uint uVar5;
  
  if ((param_2 & 1) == 0) {
    return 0x10;
  }
  iVar2 = FUN_180012f40(param_3 + 4,param_3 + 6,param_3 + 8,param_3 + 10,0);
  if (iVar2 != 0) {
    return 0xd;
  }
  cVar1 = *param_1;
  if (((cVar1 == '\x04') || (cVar1 == '\x06')) || (cVar1 == '\a')) {
    uVar5 = param_2 - 1 >> 1;
    iVar2 = (*pcRam0000000180853630)(*(undefined8 *)(param_3 + 4),param_1 + 1,uVar5);
    if (iVar2 != 0) goto code_r0x000180007375;
    iVar2 = (*pcRam0000000180853630)
                      (*(undefined8 *)(param_3 + 6),param_1 + (ulonglong)(param_2 - 1 >> 1) + 1,
                       uVar5);
    if (iVar2 != 0) goto code_r0x000180007375;
    iVar2 = (*pcRam00000001808535c8)();
    if (iVar2 != 0) goto code_r0x000180007375;
    if (param_4 == (uint *)0x0) {
      iVar2 = 0;
      lVar4 = 0;
      uVar3 = _UNK_180776cc0;
      while ((uVar3 != 0 && (uVar3 < uVar5))) {
        lVar4 = lVar4 + 1;
        iVar2 = iVar2 + 1;
        uVar3 = *(uint *)(&UNK_180776cc0 + lVar4 * 0x160);
      }
      if (*(int *)(&UNK_180776cc0 + (longlong)iVar2 * 0x160) != 0) {
        param_3[1] = iVar2;
        *(undefined **)(param_3 + 2) = &UNK_180776cc0 + (longlong)iVar2 * 0x160;
code_r0x000180007476:
        *param_3 = 0;
        return 0;
      }
    }
    else if (uVar5 == *param_4) {
      param_3[1] = 0xffffffff;
      *(uint **)(param_3 + 2) = param_4;
      goto code_r0x000180007476;
    }
  }
  iVar2 = 7;
code_r0x000180007375:
  FUN_180012fb4(*(undefined8 *)(param_3 + 4),*(undefined8 *)(param_3 + 6),
                *(undefined8 *)(param_3 + 8),*(undefined8 *)(param_3 + 10),0);
  return iVar2;
}

