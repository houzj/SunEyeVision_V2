
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d69d0(undefined8 param_1,undefined8 *param_2,char param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined *puStack_60;
  longlong *plStack_58;
  longlong *plStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  lVar7 = FUN_1805fb530(param_2,&UNK_1807cd240,0,3);
  if (lVar7 == -1) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_60 = &UNK_1807cd240;
      uStack_68 = 0x4df;
      FUN_18057a4b0(uVar8,4,&UNK_1807d5c58,&UNK_1807d5c78);
    }
  }
  else {
    puVar9 = (undefined8 *)FUN_1805815f0(param_2,auStack_40,0,lVar7);
    if (0xf < (ulonglong)puVar9[3]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar5 = atoi(puVar9);
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(auStack_40[0]);
    }
    FUN_1805d6520(param_1,&plStack_58,uVar5);
    if (plStack_58 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(3);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_60 = (undefined *)CONCAT44(puStack_60._4_4_,uVar5);
        uStack_68 = 0x4e6;
        FUN_18057a4b0(uVar8,3,&UNK_1807d5c30,&UNK_1807d5c78);
      }
    }
    else {
      puVar9 = param_2 + 2;
      if (param_3 == '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        iVar6 = (**(code **)(*plStack_58 + 0x90))(plStack_58,param_2,*puVar9);
      }
      else {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        iVar6 = (**(code **)(*plStack_58 + 0x98))(plStack_58,param_2);
      }
      if ((iVar6 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
        uVar8 = FUN_18057a310();
        uStack_68 = 0x4f6;
        FUN_18057a4b0(uVar8,4,&UNK_1807d5c08,&UNK_1807d5c78);
      }
    }
    plVar3 = plStack_50;
    if (plStack_50 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_50 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_50)(plStack_50);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_50 + 8))();
        }
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

