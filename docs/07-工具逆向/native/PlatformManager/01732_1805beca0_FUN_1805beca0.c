
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805beca0(undefined8 param_1,char *param_2,longlong param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined1 *puVar9;
  undefined4 uVar10;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  char *pcStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if ((param_2 != (char *)0x0) && (param_3 != 0)) {
    uStack_38 = 0xf;
    uStack_40 = 0;
    uStack_50 = 0;
    if (*param_2 == '\0') {
      lVar7 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    FUN_180577de0(&uStack_50,param_2,lVar7);
    lVar7 = FUN_1805820d0(&uStack_50,&UNK_1807cd47c,0,1);
    if (lVar7 - 2U < 0xfffffffffffffffd) {
      FUN_1805815f0(&uStack_50,&uStack_70,1,lVar7 + -1);
      puVar9 = &uStack_70;
      if (0xf < uStack_58) {
        puVar9 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
      }
      uVar5 = atoi(puVar9);
      lStack_88 = 0;
      plStack_80 = (longlong *)0x0;
      uVar10 = FUN_1806b0d40();
      iVar6 = FUN_1806b0ec0(uVar10,uVar5,&lStack_88);
      if ((iVar6 == 0) && (lStack_88 != 0)) {
        iVar6 = FUN_1806b8120(lStack_88,uVar5,param_3,param_4);
        if ((iVar6 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
          uVar8 = FUN_18057a310();
          uStack_98 = 0x9bb;
          pcStack_90 = param_2;
          FUN_18057a4b0(uVar8,4,&UNK_1807d1450,&UNK_1807d13a0);
        }
      }
      else {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18057a310();
          uStack_98 = 0x9b5;
          FUN_18057a4b0(uVar8,4,&UNK_1807d1428,&UNK_1807d13a0);
        }
      }
      plVar3 = plStack_80;
      if (plStack_80 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_80 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_80)(plStack_80);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_80 + 8))();
          }
        }
      }
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      uStack_70 = 0;
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_98 = 0x9ab;
        pcStack_90 = param_2;
        FUN_18057a4b0(uVar8,4,&UNK_1807cd4b0,&UNK_1807d13a0);
      }
    }
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

