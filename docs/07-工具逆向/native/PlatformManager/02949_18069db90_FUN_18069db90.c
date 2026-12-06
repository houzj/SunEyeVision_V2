
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069db90(longlong *param_1,undefined4 param_2,undefined4 *param_3,int *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined4 uStack_80;
  undefined8 *puStack_78;
  longlong *plStack_68;
  longlong *plStack_60;
  undefined8 uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar6 = (**(code **)(*param_1 + 0x28))();
  FUN_1806985d0(uVar6,&plStack_68,param_2);
  if (plStack_68 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_88 = 0x65;
      uStack_80 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807cd068,&UNK_1807ea468);
    }
  }
  else {
    iVar3 = *(int *)((longlong)plStack_68 + 0x1ac);
    *param_4 = iVar3;
    if (iVar3 - 0x18a88U < 4000) {
      *param_3 = 0x14;
    }
    else {
      *param_3 = 1;
      *param_4 = 100000;
      cVar5 = FUN_18057a5b0(2);
      if (cVar5 != '\0') {
        puStack_78 = (undefined8 *)(**(code **)(*plStack_68 + 0x100))(plStack_68,auStack_50);
        if (0xf < (ulonglong)puStack_78[3]) {
          puStack_78 = (undefined8 *)*puStack_78;
        }
        uVar6 = FUN_18057a310();
        uStack_88 = 0x72;
        uStack_80 = param_2;
        FUN_18057a4b0(uVar6,2,&UNK_1807ea430,&UNK_1807ea468);
        if (0xf < uStack_38) {
          __3_YAXPEAX_Z(auStack_50[0]);
        }
      }
    }
  }
  plVar4 = plStack_60;
  if (plStack_60 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_60 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_60)(plStack_60);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_60 + 8))();
      }
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

